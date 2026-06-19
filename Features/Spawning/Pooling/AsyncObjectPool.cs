using Cysharp.Threading.Tasks;
using EFK2.Core.Instantiate.Interfaces;
using EFK2.Core.Providers.Asset.Distributor.Interfaces;
using EFK2.Features.Spawning.Pooling.PoolEvents;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;

namespace EFK2.Features.Spawning.Pooling
{
	public sealed class AsyncObjectPool
	{
		private bool _isPrewarmed = false;

		private readonly int _capacity;

		private readonly Transform _poolContainer;

		private readonly AssetReferenceGameObject _prefabReference;

		private readonly Stack<GameObject> _inactiveInstances = new();

		private readonly Dictionary<GameObject, List<ISpawnable>> _spawnableCache = new();
		private readonly Dictionary<GameObject, List<IDespawnable>> _despawnableCache = new();

		private readonly Dictionary<GameObject, PoolableObjectTracker> _trackerCache = new();
		private readonly Dictionary<GameObject, Component> _componentCache = new();

		private readonly IAssetCreator _assetCreator;
		private readonly IAssetReleaser _assetReleaser;
		private readonly IAssetDistributor _assetDistributor;

		public AsyncObjectPool(
			IAssetCreator assetCreator, IAssetReleaser assetReleaser, IAssetDistributor assetDistributor,
			AssetReferenceGameObject prefabReference, Transform poolContainer, int capacity = 20)
		{
			_assetCreator = assetCreator;
			_assetReleaser = assetReleaser;
			_assetDistributor = assetDistributor;
			_prefabReference = prefabReference;
			_poolContainer = poolContainer;
			_capacity = capacity;
		}

		public async UniTask PrewarmAsync(int count)
		{
			if (_isPrewarmed)
				return;

			count = Mathf.Min(count, _capacity);

			for (int i = 0; i < count; i++)
			{
				var instance = await CreateInstanceAsync();

				if (instance != null)
				{
					_inactiveInstances.Push(instance);
				}
			}

			_isPrewarmed = true;
		}

		public async UniTask<GameObject> SpawnAsync(Vector3 position, Quaternion rotation, Transform parent = null)
		{
			GameObject instance = null;

			while (_inactiveInstances.Count > 0)
			{
				instance = _inactiveInstances.Pop();

				if (instance != null)
				{
					break;
				}
			}

			if (instance == null)
			{
				instance = await CreateInstanceAsync();
			}

			if (instance == null)
			{
				return null;
			}

			instance.transform.SetParent(parent);
			instance.transform.SetPositionAndRotation(position, rotation);
			instance.SetActive(true);

			if (_trackerCache.TryGetValue(instance, out var tracker))
			{
				tracker.OnSpawn();
			}

			if (_spawnableCache.TryGetValue(instance, out var poolables))
			{
				for (int i = 0; i < poolables.Count; i++)
				{
					poolables[i].OnSpawn();
				}
			}

			return instance;
		}

		public async UniTask<T> SpawnAsync<T>(Vector3 position, Quaternion rotation, Transform parent = null) where T : Component
		{
			var instanceGo = await SpawnAsync(position, rotation, parent);

			if (_componentCache.TryGetValue(instanceGo, out var component))
			{
				return component as T;
			}

			var newComponent = instanceGo.GetComponent<T>();
			_componentCache[instanceGo] = newComponent;
			return newComponent;
		}

		public void Despawn(GameObject instance)
		{
			if (_trackerCache.TryGetValue(instance, out var tracker) == false)
			{
				Object.Destroy(instance);
				return;
			}

			if (tracker.IsInPool)
			{
				Debug.LogError($"[{nameof(AsyncObjectPool)}] Попытка повторно вернуть в пул объект '{instance.name}', который уже находится в пуле. Операция прервана.", instance);
				return;
			}

			tracker.OnDespawn();

			if (_despawnableCache.TryGetValue(instance, out var poolables))
			{
				for (int i = 0; i < poolables.Count; i++)
				{
					poolables[i].OnDespawn();
				}
			}

			if (_inactiveInstances.Count < _capacity)
			{
				instance.transform.SetParent(_poolContainer);
				instance.SetActive(false);
				_inactiveInstances.Push(instance);
			}
			else
			{
				_spawnableCache.Remove(instance);
				_trackerCache.Remove(instance);
				_despawnableCache.Remove(instance);
				_componentCache.Remove(instance);

				_assetReleaser.ReleaseInstance(instance);
			}
		}

		public void ReleaseAll()
		{
			foreach (var instance in _inactiveInstances)
			{
				_assetReleaser.ReleaseInstance(instance);
			}

			_inactiveInstances.Clear();
			_spawnableCache.Clear();
			_componentCache.Clear();
			_trackerCache.Clear();
		}

		private async UniTask<GameObject> CreateInstanceAsync()
		{
			var instance = await _assetCreator.InstantiateAsync(_prefabReference, _poolContainer);

			_assetDistributor.DistributeAssetsFor(instance);

			if (instance.TryGetComponent<PoolableObjectTracker>(out var tracker) == false)
			{
				tracker = instance.AddComponent<PoolableObjectTracker>();
			}

			_trackerCache[instance] = tracker;

			instance.SetActive(false);

			_spawnableCache[instance] = GetPoolInterfacesFromInstance<ISpawnable>(instance);
			_despawnableCache[instance] = GetPoolInterfacesFromInstance<IDespawnable>(instance);

			return instance;
		}

		private List<T> GetPoolInterfacesFromInstance<T>(GameObject instance)
		{
			var poolables = new List<T>();
			instance.GetComponentsInChildren(true, poolables);
			return poolables;
		}
	}
}
