using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using EFK2.Features.AI.ContextStateMachine;
using EFK2.Features.AI.Data.Builder.Interfaces;
using EFK2.Features.AI.Data.Context;
using EFK2.Features.AI.Data.Context.Holders;
using EFK2.Features.AI.Data.Factories;
using EFK2.Features.AI.Data.Recipes;
using EFK2.Features.Difficulties.Interfaces;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.GameFlow.Pause.Interfaces;
using EFK2.Features.Player.Container.Interfaces;
using EFK2.Features.Player.Healthing;
using EFK2.Features.Player.Healthing.Interfaces;
using EFK2.Features.Spawning.Handlers;
using EFK2.Features.Spawning.Handlers.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using EFK2.Features.Spawning.Return.Interfaces;
using Pathfinding;
using System;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using Zenject;
using IPoolable = EFK2.Features.Spawning.Pooling.Interfaces.IPoolable;

namespace EFK2.Features.AI
{
	[SelectionBase]
	[RequireComponent(typeof(AIPath), typeof(CapsuleCollider))]
	public class EnemyFacade : MonoBehaviour, IPauseable, IPoolable, IDamagable, IReturnable, IEventReceiver<PlayerDiedSignal>
	{
		[Header("Main")]
		[SerializeField] private string _enemyName;
		[SerializeField] private EnemyAIRecipe _aiRecipe;

		[Header("Core Components")]
		[SerializeField] private Animator _animator;
		[SerializeField] private Health _health;
		[SerializeField] private AIPath _aiPath;
		[SerializeField] private CapsuleCollider _capsuleCollider;
		[SerializeField] private Renderer _renderer;
		[SerializeField] private float _delayBeforeDespawn;

		private State _initialState;
		private State _idleStateOnTargetDeath;

		private Transform _target;

		private AIContext _context;

		private DiContainer _parentContainer;
		private PauseService _pauseService;
		private EventBus _eventBus;

		private IDespawnHandler _despawnHandler;

		private IDifficultService _difficultService;
		private IAIStateMachineBuilder _stateMachineBuilder;
		private IPoolObjectDespawner _poolObjectDespawner;

		private readonly StateMachine _stateMachine = new();
		private readonly UniqueId _uniqueId = new();

		public bool IsPaused { get; private set; } = false;

		public UniqueId Id => _uniqueId;

		public Animator Animator => _animator;
		public Transform Transform => transform;
		public Renderer MainRenderer => _renderer;
		public bool CanProcessAnimationEvents { get; set; }

		private void Awake()
		{
			_despawnHandler = new DespawnHandler<EnemyFacade>(_poolObjectDespawner, this, _delayBeforeDespawn);

			SubscribeToEvents();

			InstallComponents();

			ConfigureEnemy();

			BuildStateMachine();
		}

		private void Update()
		{
			if (IsPaused)
				return;

			_stateMachine.Run();
		}

		private void FixedUpdate()
		{
			if (IsPaused)
				return;

			_stateMachine.FixedRun();
		}

		private void OnDestroy()
		{
			_eventBus.Unsubscribe(this);

			_pauseService.Unregister(this);
		}

		[Inject]
		public void Construct(
			IPoolObjectDespawner poolObjectDespawner, IAIStateMachineBuilder stateMachineBuilder,
			IPlayerContainer playerContainer, IDifficultService difficultService, DiContainer parentContainer,
			PauseService pauseService, EventBus eventBus)
		{
			_parentContainer = parentContainer;
			_stateMachineBuilder = stateMachineBuilder;
			_eventBus = eventBus;
			_difficultService = difficultService;
			_poolObjectDespawner = poolObjectDespawner;
			_pauseService = pauseService;
			_target = playerContainer.Player;
		}

		public void SetPause(bool isPaused)
		{
			ChangePauseState(isPaused);
		}

		public void OnEvent(PlayerDiedSignal @event)
		{
			OnTargetDied();
		}

		public void TakeDamage(float damage)
		{
			_health.TakeDamage(damage);
		}

		public void ResetAndTeleport(Vector3 position)
		{
			_aiPath.Teleport(position);
		}

		public void OnSpawn()
		{
			OnEnemySpawned();
		}

		public void OnDespawn()
		{
			OnEnemyDespawned();
		}

		public int GetCurrentLogicalStateHash()
		{
			var currentState = _stateMachine.CurrentState;

			return Animator.StringToHash(
				currentState == null || string.IsNullOrEmpty(currentState.AnimatorStateName)
				? "Idle"
				: currentState.AnimatorStateName);
		}

		private void BuildStateMachine()
		{
			if (_aiRecipe == null)
			{
				Debug.LogError($"На враге '{gameObject.name}' не назначен AI Builder!", this);
				return;
			}

			_context = CreateContext();

			var factories = CreateFactories(_context);

			var recipe = _aiRecipe.Build(_context, this, factories);

			_stateMachineBuilder.Build(_stateMachine, recipe.States, recipe.Transitions, recipe.AnyTransitions);

			_initialState = recipe.InitialState;
			_idleStateOnTargetDeath = recipe.States.FirstOrDefault(s => s.Name == "Idle")?.State;
		}

		private void ConfigureEnemy()
		{
			_aiRecipe.Configure(_difficultService.DifficultConfiguration.GetEnemyConfigByName(_enemyName), this);
		}

		private AIContext CreateContext()
		{
			var context = new AIContext();

			AddHolders(context);

			context.Add(AIContextKeys.AgentTransformKey, transform);
			context.Add(AIContextKeys.AnimatorKey, _animator);
			context.Add(AIContextKeys.TargetTransformKey, _target);
			context.Add(AIContextKeys.AIPathKey, _aiPath);
			context.Add(AIContextKeys.HealthKey, _health);
			context.Add<Action>(AIContextKeys.EnemyDiedActionKey, OnEnemyDied);

			return context;
		}

		private void AddHolders(AIContext context)
		{
			if (TryGetComponent<AIReferenceHolder>(out var referenceHolder))
			{
				foreach (var reference in referenceHolder.References)
				{
					context.Add(reference.Key, reference.Value);
				}
			}

			if (TryGetComponent<AICallbackHolder>(out var callbackHolder))
			{
				foreach (var callback in callbackHolder.References)
				{
					context.Add(callback.Key, callback.Value);
				}
			}
		}

		private (AnimationBehaviourFactory anim, MovementBehaviourFactory move, ConditionFactory cond, SpecialBehaviourFactory special) CreateFactories(AIContext context)
		{
			var enemyContainer = _parentContainer.CreateSubContainer();

			enemyContainer.Bind<AIContext>().FromInstance(context).AsSingle();

			enemyContainer.Bind<AnimationBehaviourFactory>().AsSingle();
			enemyContainer.Bind<MovementBehaviourFactory>().AsSingle();
			enemyContainer.Bind<ConditionFactory>().AsSingle();
			enemyContainer.Bind<SpecialBehaviourFactory>().AsSingle();

			var factories = (
				anim: enemyContainer.Resolve<AnimationBehaviourFactory>(),
				move: enemyContainer.Resolve<MovementBehaviourFactory>(),
				cond: enemyContainer.Resolve<ConditionFactory>(),
				special: enemyContainer.Resolve<SpecialBehaviourFactory>()
			);

			return factories;
		}

		private void InstallComponents()
		{
			_capsuleCollider = GetComponent<CapsuleCollider>();
		}

		private void SubscribeToEvents()
		{
			_pauseService.Register(this);

			_eventBus.Subscribe(this);
		}

		private void ChangePauseState(bool isPaused)
		{
			IsPaused = isPaused;

			_aiPath.isStopped = isPaused;

			_animator.speed = isPaused ? 0f : 1f;
		}

		private void OnEnemySpawned()
		{
			enabled = true;

			_capsuleCollider.enabled = true;

			_health.Ressurect();

			_stateMachine.SetState(_initialState);

			_context.Get<UnityEvent>("EnemySpawnedCallback")?.Invoke();
		}

		private void OnEnemyDespawned()
		{
			_eventBus.Raise(new EnemyDiedSignal());

			enabled = false;
		}

		private void OnTargetDied()
		{
			_stateMachine.TransitionsEnabled = false;

			if (_idleStateOnTargetDeath != null)
			{
				_stateMachine.SetState(_idleStateOnTargetDeath);
			}
		}

		private void OnEnemyDied()
		{
			_capsuleCollider.enabled = false;

			_despawnHandler.Despawn();

			_context.Get<UnityEvent>("EnemyDiedCallback")?.Invoke();
		}
	}
}
