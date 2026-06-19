using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using EFK2.Features.Difficulties.Interfaces;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.GameFlow.Pause.Interfaces;
using EFK2.Features.GameFlow.Start;
using EFK2.Features.GameFlow.Start.Interfaces;
using EFK2.Features.Player.Collectables.Placer.Scheduler;
using EFK2.Features.Player.Collectables.Placer.Scheduler.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using EFK2.Features.Spawning.SpawnPoints.Provider;
using EFK2.Features.Spawning.SpawnPoints.Provider.Interfaces;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Collectables.Placer
{
	[RequireComponent(typeof(SpawnPointProvider))]
	public class CollectableItemPlacer : MonoBehaviour, IEventReceiver<CollectableItemDespawnedSignal>, IEventReceiver<PlayerDiedSignal>, IPauseable, IStartable
	{
		[Header("Configuration")]
		[SerializeField] private List<AssetReferenceGameObject> _collectableItemPrefabReferences;
		[SerializeField] private int _maxCollectableItemsCount;

		private bool _isPaused = false;
		private bool _isRunning = false;

		private StartableService _startableService;
		private PauseService _pauseService;
		private EventBus _eventBus;

		private ICollectableItemScheduler _scheduler;
		private ISpawnPointProvider _spawnPointProvider;
		private IPoolObjectSpawner _spawner;
		private IDifficultService _difficultService;

		private readonly UniqueId _uniqueId = new();

		public UniqueId Id => _uniqueId;

		private void OnEnable()
		{
			_startableService.Register(this);
			_pauseService.Register(this);
			_eventBus.Subscribe(this as IEventReceiver<CollectableItemDespawnedSignal>);
			_eventBus.Subscribe(this as IEventReceiver<PlayerDiedSignal>);
		}

		private void OnDisable()
		{
			_startableService.Unregister(this);
			_pauseService.Unregister(this);
			_eventBus.Unsubscribe(this as IEventReceiver<CollectableItemDespawnedSignal>);
			_eventBus.Unsubscribe(this as IEventReceiver<PlayerDiedSignal>);
		}

		private void Start()
		{
			_spawnPointProvider = GetComponent<ISpawnPointProvider>();
		}

		private void Update()
		{
			if (_isPaused || _isRunning == false || _scheduler == null)
				return;

			_scheduler.Tick(Time.deltaTime);
		}

		[Inject]
		public void Construct(IPoolObjectSpawner spawner, IDifficultService difficultService, StartableService startableService, PauseService pauseService, EventBus eventBus)
		{
			_spawner = spawner;
			_difficultService = difficultService;
			_pauseService = pauseService;
			_startableService = startableService;
			_eventBus = eventBus;
		}

		public void StartGame()
		{
			if (_difficultService.DifficultConfiguration.EnableSpawnItems == false)
			{
				enabled = false;
				return;
			}

			_isRunning = true;

			_scheduler = new CollectableItemScheduler(
				_spawner,
				_spawnPointProvider.SpawnPoints,
				_collectableItemPrefabReferences,
				_maxCollectableItemsCount,
				_difficultService.DifficultConfiguration.ItemSpawnInterval
			);
		}

		public void SetPause(bool isPaused) => _isPaused = isPaused;

		public void OnEvent(CollectableItemDespawnedSignal @event) => _scheduler?.OnItemCollected(@event.CollectableItem);

		public void OnEvent(PlayerDiedSignal @event) => _isRunning = false;
	}
}