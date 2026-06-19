using Cysharp.Threading.Tasks;
using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using EFK2.Core.Extensions;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Core.Localization.Interfaces;
using EFK2.Features.Difficulties.Interfaces;
using EFK2.Features.GameFlow.LevelManagment;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.GameFlow.Pause.Interfaces;
using EFK2.Features.GameFlow.Start;
using EFK2.Features.GameFlow.Start.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using EFK2.Features.Spawning.Provider.Interfaces;
using EFK2.Features.Spawning.SpawnPoints;
using EFK2.Features.Spawning.SpawnPoints.Provider;
using EFK2.Features.Spawning.SpawnPoints.Provider.Interfaces;
using EFK2.Features.UI.HUD.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Spawning.Factory
{
	[RequireComponent(typeof(EnemySpawnPointProvider))]
	public class EnemyFactory : MonoBehaviour, IAsyncInitializable, IPauseable, IStartable, IEventReceiver<EnemyDiedSignal>
	{
		[Header("Waves")]
		[SerializeField] private List<AssetReferenceT<AttackWave>> _attackWaveReferences;

		private bool _isPaused = false;
		private bool _isInitialized = false;

		private float _spawnDelay;

		private int _currentWaveIndex = -1;
		private int _remainingEnemies;
		private int _totalEnemies;

		private AttackWave _currentWave;

		private PauseService _pauseService;
		private StartableService _startableService;
		private EventBus _eventBus;

		private IEnemySpawnPointProvider _enemySpawnPointProvider;
		private ILocalizationService _localizationService;
		private IPlayerMessangerService _playerMessanger;

		private IAttackWaveLoader _attackWaveLoader;
		private IAttackWaveReleaser _attackWaveReleaser;

		private IPoolObjectSpawner _poolObjectSpawner;

		private readonly UniqueId _uniqueId = new();
		private readonly List<AttackWave> _attackWaves = new();
		private readonly Dictionary<AssetReferenceGameObject, int> _spawnedEnemies = new();

		public UniqueId Id => _uniqueId;

		public event Action<int> WaveChanged;
		public event Action<int> EnemiesCountChanged;

		private const string NewWaveText = "NewWaveText";

		private void OnEnable()
		{
			_startableService.Register(this);

			_pauseService.Register(this);

			_eventBus.Subscribe(this);
		}

		private void OnDisable()
		{
			_startableService.Unregister(this);

			_pauseService.Unregister(this);

			_eventBus.Unsubscribe(this);
		}

		[Inject]
		public void Construct(
			StartableService startableService, PauseService pauseService, EventBus eventBus, IPoolObjectSpawner poolObjectSpawner,
			IAttackWaveLoader attackWaveLoader, IAttackWaveReleaser attackWaveReleaser, IDifficultService difficultService,
			IPlayerMessangerService textAnimator, ILocalizationService localizationService)
		{
			_pauseService = pauseService;
			_startableService = startableService;
			_eventBus = eventBus;
			_playerMessanger = textAnimator;
			_localizationService = localizationService;
			_attackWaveLoader = attackWaveLoader;
			_attackWaveReleaser = attackWaveReleaser;
			_poolObjectSpawner = poolObjectSpawner;
			_spawnDelay = difficultService.DifficultConfiguration.EnemySpawnDelay;
			_enemySpawnPointProvider = GetComponent<IEnemySpawnPointProvider>();
		}

		public async UniTask InitializeAsync()
		{
			await LoadAttackWavesAsync();

			CalculateTotalEnemies(_attackWaves[0]);

			_isInitialized = true;
		}

		public void SetPause(bool isPaused)
		{
			_isPaused = isPaused;
		}

		public void StartGame()
		{
			if (_isInitialized == false)
			{
				Debug.LogError($"[{nameof(EnemyFactory)}] Фабрика врагов не была инициализирована!");
				return;
			}

			SetupNewWave();

			EnemiesCountChanged?.Invoke(_remainingEnemies);
		}

		public void OnEvent(EnemyDiedSignal @event)
		{
			_remainingEnemies--;

			if (_remainingEnemies == 0)
			{
				_attackWaveReleaser.ReleaseWave(_currentWave);
				SetupNewWave();
			}

			EnemiesCountChanged?.Invoke(_remainingEnemies);
		}

		private async UniTask LoadAttackWavesAsync()
		{
			_attackWaves.Clear();

			for (int i = 0; i < _attackWaveReferences.Count; i++)
			{
				AttackWave loadedAttackWave = await _attackWaveLoader.LoadWaveAsync(_attackWaveReferences[i]);

				_attackWaves.Add(loadedAttackWave);
			}
		}

		private async UniTaskVoid SpawnEnemies()
		{
			int spawnedEnemies = 0;

			while (spawnedEnemies != _totalEnemies)
			{
				if (_isPaused == false)
				{
					await SpawnEnemy();

					spawnedEnemies++;

					await UniTask.Delay(TimeSpan.FromSeconds(_spawnDelay));
				}

				await UniTask.Yield(PlayerLoopTiming.Update);
			}
		}

		private async UniTask SpawnEnemy()
		{
			SpawnPoint currentSpawnPoint = _enemySpawnPointProvider.SpawnPoints.PickRandomElementInCollection();

			EnemyType currentEnemy;

			while (true)
			{
				currentEnemy = _currentWave.EnemyOnWaves.PickRandomElementInCollection();

				if (_spawnedEnemies.ContainsKey(currentEnemy.EnemyReference) == false)
					_spawnedEnemies.Add(currentEnemy.EnemyReference, 0);

				if (_spawnedEnemies[currentEnemy.EnemyReference] < currentEnemy.EnemiesCountShouldBeSpawned)
					break;
			}

			await _poolObjectSpawner.SpawnAsync(currentEnemy.EnemyReference, currentSpawnPoint.transform.position, Quaternion.identity);

			currentSpawnPoint.OnObjectSpawned();

			_spawnedEnemies[currentEnemy.EnemyReference]++;
		}

		private void SetupNewWave()
		{
			_currentWaveIndex++;

			if (_currentWaveIndex >= _attackWaveReferences.Count)
			{
				_eventBus.Raise(new AllWavesCompleteSignal());

				return;
			}

			_spawnedEnemies.Clear();

			_currentWave = _attackWaves[_currentWaveIndex];

			WaveChanged?.Invoke(_currentWaveIndex + 1);

			if (_currentWaveIndex != 0)
				_playerMessanger.ShowMessage(_localizationService.GetLocalizedValue(NewWaveText));

			CalculateTotalEnemies(_currentWave);

			SpawnEnemies().Forget();
		}

		private void CalculateTotalEnemies(AttackWave currentWave)
		{
			_remainingEnemies = 0;

			_totalEnemies = 0;

			for (int i = 0; i < currentWave.EnemyOnWaves.Count; i++)
			{
				_remainingEnemies += currentWave.EnemyOnWaves[i].EnemiesCountShouldBeSpawned;

				_totalEnemies += currentWave.EnemyOnWaves[i].EnemiesCountShouldBeSpawned;
			}
		}
	}
}