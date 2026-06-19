using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using EFK2.Features.Spawning.Pooling.Providers.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;
using ZLinq;

namespace EFK2.Features.Spawning.Pooling
{
	public class AsyncPoolLifetime : MonoBehaviour, IAsyncInitializable
	{
		[SerializeField] private AssetReferenceT<PoolPreset> _scenePoolPresetReference;

		private IObjectPoolService _poolService;

		private IPoolPresetLoader _poolPresetLoader;
		private IPoolPresetReleaser _poolPresetReleaser;

		[Inject]
		public void Construct(IObjectPoolService poolService, IPoolPresetLoader poolPresetLoader, IPoolPresetReleaser poolPresetReleaser)
		{
			_poolService = poolService;
			_poolPresetLoader = poolPresetLoader;
			_poolPresetReleaser = poolPresetReleaser;
		}

		public async UniTask InitializeAsync()
		{
			PoolPreset loadedPool = await _poolPresetLoader.LoadPresetAsync(_scenePoolPresetReference);

			if (loadedPool == null || loadedPool.PoolPresets.Count == 0)
			{
				Debug.Log($"[{nameof(AsyncPoolLifetime)}] PoolPreset для этой сцены не назначен или пуст. Пропускаю предзагрузку.");
				return;
			}

			var prewarmTasks = loadedPool.PoolPresets
				.AsValueEnumerable()
				.Select(entry => _poolService.PrewarmPoolAsync(entry.PrefabReference, entry.PrewarmCount, entry.Capacity))
				.ToList();

			await UniTask.WhenAll(prewarmTasks);

			_poolPresetReleaser.ReleasePoolPreset(loadedPool);
		}

		private void OnDestroy()
		{
			if (_poolService != null)
			{
				Debug.Log($"[{nameof(AsyncPoolLifetime)}] Сцена '{gameObject.scene.name}' уничтожается. Очищаю все пулы...");
				_poolService.ClearAllPools();
			}
		}
	}
}
