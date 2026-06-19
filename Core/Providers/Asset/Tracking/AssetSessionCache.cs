using Cysharp.Threading.Tasks;
using EFK2.Core.Extensions;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Handle.Interfaces;
using EFK2.Core.Providers.Asset.Interfaces;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;
using ZLinq;

namespace EFK2.Core.Providers.Asset.Tracking
{
	public sealed class AssetSessionCache<T> : ITrackedAssetLoader<T>, ITrackedAssetReleaser<T> where T : Object
	{
		private string _lastKey;

		private readonly CachePolicy _cachePolicy;
		private readonly TrackingPolicy _trackPolicy;

		private readonly Dictionary<string, IAssetHandle<T>> _trackedHandles = new();
		private readonly Dictionary<T, string> _trackedKeys = new();

		private readonly IAssetLoader<T> _loader;
		private readonly IAssetDisposer<T> _disposer;

		[Inject]
		public AssetSessionCache(
			IAssetLoader<T> loader, IAssetDisposer<T> disposer, TrackingPolicy trackPolicy = TrackingPolicy.TrackAll,
			CachePolicy cachePolicy = CachePolicy.Forever)
		{
			_loader = loader;
			_disposer = disposer;
			_trackPolicy = trackPolicy;
			_cachePolicy = cachePolicy;
		}

		public async UniTask<T> LoadTrackedAsync(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return null;
			}

			if (_trackedHandles.TryGetValue(key, out var existingAsset))
			{
				return existingAsset?.Asset;
			}

			if (_trackPolicy == TrackingPolicy.TrackLastOnly && string.IsNullOrEmpty(_lastKey) == false)
			{
				ReleaseTrackedAsset(_lastKey);
			}

			IAssetHandle<T> handle = await _loader.LoadAssetAsync(key, _cachePolicy);

			if (handle != null && handle.IsValid)
			{
				_trackedHandles[key] = handle;
				_trackedKeys[handle.Asset] = key;

				handle.OnDispose += OnHandleInvalidatedByProvider;
			}

			return handle?.Asset;
		}

		public async UniTask<T> LoadTrackedAsync(AssetReferenceT<T> reference)
		{
			if (reference.CheckAssetReferenceForNotNull() == false)
			{
				Debug.LogWarning($"[AssetSessionCache<{typeof(T).Name}>] Попытка загрузить ассет по недействительному ключу.");
				return null;
			}

			return await LoadTrackedAsync(reference.AssetGUID);
		}

		public bool ReleaseTrackedAsset(AssetReferenceT<T> reference)
		{
			if (reference.CheckAssetReferenceForNotNull() == false)
				return false;

			return ReleaseTrackedAsset(reference.AssetGUID);
		}

		public bool ReleaseTrackedAsset(T assetInstance)
		{
			if (assetInstance == null)
				return false;

			if (_trackedKeys.TryGetValue(assetInstance, out var key))
			{
				return ReleaseTrackedAsset(key);
			}

			return false;
		}

		public bool ReleaseTrackedAsset(string key)
		{
			if (string.IsNullOrEmpty(key) || _trackedHandles.TryGetValue(key, out var handle) == false)
			{
				return false;
			}

			if (key.ValidateAsset(_loader) == false)
			{
				return false;
			}

			handle.OnDispose -= OnHandleInvalidatedByProvider;

			_trackedHandles.Remove(key);
			_trackedKeys.Remove(handle.Asset);
			_disposer.ReleaseAsset(key);

			if (_lastKey == key)
			{
				_lastKey = _trackedHandles.Keys.LastOrDefault();
			}

			return true;
		}

		public void ReleaseAllTracked()
		{
			List<T> tracked = _trackedKeys.Keys.ToList();

			for (int i = 0; i < tracked.Count; i++)
			{
				ReleaseTrackedAsset(tracked[i]);
			}
		}

		public void Dispose()
		{
			ReleaseAllTracked();
		}

		private void OnHandleInvalidatedByProvider(IAssetHandle<T> deadHandle)
		{
			string key = deadHandle.Key;

			if (_trackedHandles.ContainsKey(key))
			{
				_trackedHandles.Remove(key);

				var pair = _trackedKeys
					.AsValueEnumerable()
					.FirstOrDefault(kv => kv.Value == key);

				if (pair.Value != null)
				{
					_trackedKeys.Remove(pair.Key);
				}

				Debug.LogWarning($"[AssetSessionCache<{typeof(T).Name}>] Отслеживаемый ассет '{key}' был принудительно выгружен провайдером. Ссылка удалена из сессии.");
			}
		}
	}
}
