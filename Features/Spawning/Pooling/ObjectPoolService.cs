using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Interfaces;
using EFK2.Core.Instantiate.Interfaces;
using EFK2.Core.Providers.Asset.Distributor.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;
using Object = UnityEngine.Object;

namespace EFK2.Features.Spawning.Pooling
{
	public sealed class ObjectPoolService : IObjectPoolService, IPoolObjectSpawner, IPoolObjectDespawner, IDisposable
	{
		private readonly Dictionary<GameObject, AssetReferenceGameObject> _activeInstances = new();
		private readonly Dictionary<string, AsyncObjectPool> _pools = new();
		private readonly HashSet<string> _prewarmedPools = new();

		private readonly IAssetCreator _assetCreator;
		private readonly IAssetReleaser _assetReleaser;
		private readonly IAssetDistributor _assetDistributor;

		[Inject]
		public ObjectPoolService(IAssetCreator assetCreator, IAssetReleaser assetReleaser, IAssetDistributor assetDistributor)
		{
			_assetCreator = assetCreator;
			_assetReleaser = assetReleaser;
			_assetDistributor = assetDistributor;
		}

		public async UniTask PrewarmPoolAsync(AssetReferenceGameObject prefabRef, int prewarmCount, int capacity)
		{
			string key = prefabRef.AssetGUID;

			if (_prewarmedPools.Contains(key))
			{
				Debug.LogWarning($"[{nameof(ObjectPoolService)}] Попытка повторной предзагрузки для пула '{prefabRef.AssetGUID}'. Операция пропущена.");
				return;
			}

			var pool = GetOrCreatePool(prefabRef, capacity);
			await pool.PrewarmAsync(prewarmCount);

			_prewarmedPools.Add(key);
		}

		public async UniTask<GameObject> SpawnAsync(AssetReferenceGameObject prefabRef, Vector3 position, Quaternion rotation, Transform parent = null)
		{
			var pool = GetOrCreatePool(prefabRef);
			var instance = await pool.SpawnAsync(position, rotation, parent);

			if (instance != null)
			{
				_activeInstances[instance] = prefabRef;
			}

			return instance;
		}

		public async UniTask<T> SpawnAsync<T>(AssetReferenceGameObject prefabRef, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
		{
			var pool = GetOrCreatePool(prefabRef);
			var instance = await pool.SpawnAsync<T>(position, rotation, parent);

			if (instance != null)
			{
				_activeInstances[instance.gameObject] = prefabRef;
			}

			return instance;
		}

		public async UniTask<T> SpawnAsync<T, TArgs>(AssetReferenceGameObject prefabRef, TArgs args, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
		{
			var pool = GetOrCreatePool(prefabRef);
			var instance = await pool.SpawnAsync<T>(position, rotation, parent);

			if (instance != null)
			{
				_activeInstances[instance.gameObject] = prefabRef;

				if (instance.TryGetComponent<IInitializable<TArgs>>(out var initializable))
				{
					initializable.Initialize(args);
				}
			}

			return instance;
		}

		public void Despawn(GameObject instance)
		{
			if (instance == null)
				return;

			if (_activeInstances.TryGetValue(instance, out var prefabRef))
			{
				if (_pools.TryGetValue(prefabRef.AssetGUID, out var pool))
				{
					pool.Despawn(instance);
				}

				_activeInstances.Remove(instance);
			}
			else
			{
				Debug.LogWarning($"[{nameof(ObjectPoolService)}] Попытка вернуть в пул объект '{instance.name}', который не отслеживается. Объект будет уничтожен.");
				Object.Destroy(instance);
			}
		}

		public void Despawn(GameObject instance, float delay)
		{
			DespawnInternalAsync(instance, delay).Forget();
		}

		public void ClearAllPools()
		{
			Dispose();

			Debug.Log($"[{nameof(ObjectPoolService)}] Все пулы были очищены.");
		}

		private async UniTaskVoid DespawnInternalAsync(GameObject instance, float delay)
		{
			if (instance == null)
				return;

			var cancellationToken = instance.GetCancellationTokenOnDestroy();

			try
			{
				await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: cancellationToken);

				Despawn(instance);
			}
			catch (OperationCanceledException)
			{

			}
		}

		private AsyncObjectPool GetOrCreatePool(AssetReferenceGameObject prefabRef, int capacity = 20)
		{
			string key = prefabRef.AssetGUID;

			if (_pools.TryGetValue(key, out var pool) == false)
			{
				var poolContainer = new GameObject($"Pool Container").transform;

				pool = new AsyncObjectPool(_assetCreator, _assetReleaser, _assetDistributor, prefabRef, poolContainer, capacity);
				_pools[key] = pool;
			}

			return pool;
		}

		public void Dispose()
		{
			foreach (var pool in _pools.Values)
			{
				pool.ReleaseAll();
			}

			_pools.Clear();
			_prewarmedPools.Clear();
			_activeInstances.Clear();
		}
	}
}
