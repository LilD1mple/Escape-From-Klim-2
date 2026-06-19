using Cysharp.Threading.Tasks;
using EFK2.Core.Extensions;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Handle;
using EFK2.Core.Providers.Asset.Handle.Interfaces;
using EFK2.Core.Providers.Asset.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Zenject;
using ZLinq;
using Object = UnityEngine.Object;

namespace EFK2.Core.Providers.Asset
{
	public sealed class AddressableAssetProvider<T> : IAssetLoader<T>, IAssetDisposer<T>, ILateDisposable where T : Object
	{
		private readonly LRUCache<string, IAssetHandle<T>> _lruAssetCache;

		private readonly Dictionary<string, Task<IAssetHandle<T>>> _loadingTasks = new();
		private readonly Dictionary<string, IAssetHandle<T>> _temporaryAssets = new();

		private readonly HashSet<string> _releasedKeys = new();

		public AddressableAssetProvider(int foreverCacheCapacity = 16)
		{
			_lruAssetCache = new LRUCache<string, IAssetHandle<T>>(foreverCacheCapacity);

			_lruAssetCache.ItemEject += OnEjectedFromLRU;
		}

		public async UniTask<IAssetHandle<T>> LoadAssetAsync(string key, CachePolicy cachePolicy = CachePolicy.Forever)
		{
			if (string.IsNullOrEmpty(key))
			{
				Debug.LogWarning($"[AssetProvider<{typeof(T).Name}>] Попытка загрузить ассет с пустым или null ключом.");
				return null;
			}

			if (_releasedKeys.Contains(key))
			{
				_temporaryAssets.Remove(key);
				_releasedKeys.Remove(key);
				Debug.Log($"[AssetProvider<{typeof(T).Name}>] Повторный запрос на загрузку ранее освобожденного ассета по ключу '{key}'. Начинаю новую загрузку.");
			}

			if (cachePolicy == CachePolicy.Forever && _lruAssetCache.TryGetValue(key, out IAssetHandle<T> cachedAsset))
			{
				return cachedAsset;
			}
			if (cachePolicy == CachePolicy.Temporary && _temporaryAssets.TryGetValue(key, out IAssetHandle<T> tempAsset))
			{
				return tempAsset;
			}

			if (_loadingTasks.TryGetValue(key, out var loadingTask))
			{
				return await loadingTask;
			}

			Task<IAssetHandle<T>> newLoadingTask = LoadAssetAsyncInternal(key, cachePolicy);
			_loadingTasks.Add(key, newLoadingTask);

			return await newLoadingTask;
		}

		public async UniTask<IAssetHandle<T>> LoadAssetAsync(AssetReferenceT<T> reference, CachePolicy cachePolicy = CachePolicy.Forever)
		{
			if (reference.CheckAssetReferenceForNotNull() == false)
			{
				Debug.LogWarning($"[AssetProvider<{typeof(T).Name}>] Попытка загрузить ассет через недействительный AssetReference.");
				return null;
			}

			return await LoadAssetAsync(reference.AssetGUID, cachePolicy);
		}

		public void ReleaseAsset(string key)
		{
			if (string.IsNullOrEmpty(key))
				return;

			IAssetHandle<T> handleToRelease = null;

			if (_lruAssetCache.TryGetValue(key, out var lruAsset))
			{
				handleToRelease = lruAsset;
				_lruAssetCache.Remove(key);
			}
			else if (_temporaryAssets.TryGetValue(key, out var tempAsset))
			{
				handleToRelease = tempAsset;
				_temporaryAssets.Remove(key);
			}

			if (handleToRelease != null && handleToRelease.IsValid)
			{
				Addressables.Release(handleToRelease.Asset);
				handleToRelease.Dispose();
			}
		}

		public void ReleaseAsset(AssetReferenceT<T> reference)
		{
			if (reference.CheckAssetReferenceForNotNull())
			{
				ReleaseAsset(reference.AssetGUID);
			}
		}

		public bool IsAssetLoaded(string key)
		{
			if (string.IsNullOrEmpty(key))
				return false;

			return _lruAssetCache.ContainsKey(key) || _temporaryAssets.ContainsKey(key);
		}

		public void LateDispose()
		{
			_lruAssetCache.ItemEject -= OnEjectedFromLRU;

			ReleaseAllAssets();
		}

		private void OnEjectedFromLRU(IAssetHandle<T> ejectedHandle)
		{
			ReleaseAsset(ejectedHandle.Key);
		}

		private void ReleaseAllAssets()
		{
			var allKeysToRelease = _lruAssetCache
				.AsValueEnumerable()
				.Select(kvp => kvp.Key)
				.Concat(_temporaryAssets.Keys)
				.Distinct()
				.ToList();

			for (int i = 0; i < allKeysToRelease.Count; i++)
			{
				ReleaseAsset(allKeysToRelease[i]);
			}

			_lruAssetCache.Clear();
			_temporaryAssets.Clear();
			_loadingTasks.Clear();
		}

		private async Task<IAssetHandle<T>> LoadAssetAsyncInternal(string key, CachePolicy policy)
		{
			try
			{
				AsyncOperationHandle<T> handle = Addressables.LoadAssetAsync<T>(key);
				T asset = await handle;

				if (handle.Status != AsyncOperationStatus.Succeeded)
				{
					Debug.LogError($"[AssetProvider<{typeof(T).Name}>] Не удалось загрузить ассет по ключу '{key}'. Ошибка: {handle.OperationException}");
					Addressables.Release(handle);
					return null;
				}

				var assetHandle = new AssetHandle<T>(key, asset);

				if (policy == CachePolicy.Forever)
				{
					_lruAssetCache.Add(key, assetHandle);
				}
				else
				{
					_temporaryAssets.Add(key, assetHandle);
				}

				return assetHandle;
			}
			finally
			{
				_loadingTasks.Remove(key);
			}
		}
	}
}
