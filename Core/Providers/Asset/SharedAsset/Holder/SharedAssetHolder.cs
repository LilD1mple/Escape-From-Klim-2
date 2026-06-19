using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Holder.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Core.Providers.Asset.Holder
{
	public sealed class SharedAssetHolder<T> : ISharedAssetHolder<T>, IAsyncInitializable, IDisposable where T : UnityEngine.Object
	{
		private T _loadedAsset;

		private readonly AssetReference _assetReference;

		private readonly UniTaskCompletionSource _completionTask = new();

		private readonly ITrackedAssetLoader<T> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<T> _trackedAssetReleaser;

		[Inject]
		public SharedAssetHolder(IAssetProviderFactory assetProviderFactory, AssetReference assetReference)
		{
			var sessionCache = new AssetSessionCache<T>(assetProviderFactory.GetLoader<T>(), assetProviderFactory.GetDisposer<T>(), TrackingPolicy.TrackLastOnly);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
			_assetReference = assetReference;
		}

		public UniTask InitializationTask => _completionTask.Task;

		public async UniTask InitializeAsync()
		{
			_loadedAsset = await _trackedAssetLoader.LoadTrackedAsync(_assetReference.AssetGUID);

			if (_loadedAsset == null)
			{
				UnityEngine.Debug.LogError($"[SharedAssetHolder<{typeof(T).Name}>] Не удалось предзагрузить общий ассет по ключу: '{_assetReference.AssetGUID}'");
			}

			_completionTask.TrySetResult();
		}

		public T Get()
		{
			if (_loadedAsset == null)
			{
				UnityEngine.Debug.LogWarning($"[SharedAssetHolder<{typeof(T).Name}>] Попытка получить доступ к общему ассету до завершения его загрузки!");
			}

			return _loadedAsset;
		}

		public void Dispose()
		{
			_trackedAssetReleaser.Dispose();
		}
	}
}
