using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;
using ZLinq;

namespace EFK2.Features.GameFlow.Scenes
{
	public sealed class LoadingScreenCache : IAsyncInitializable, IDisposable
	{
		private readonly List<AssetReferenceGameObject> _loadingScreenReferences;

		private readonly ITrackedAssetLoader<GameObject> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<GameObject> _trackedAssetReleaser;

		[Inject]
		public LoadingScreenCache(IAssetProviderFactory assetProviderFactory, List<AssetReferenceGameObject> loadingScreenReferences)
		{
			var sessionCache = new AssetSessionCache<GameObject>(assetProviderFactory.GetLoader<GameObject>(), assetProviderFactory.GetDisposer<GameObject>());

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
			_loadingScreenReferences = loadingScreenReferences;
		}

		public async UniTask InitializeAsync()
		{
			await LoadAndCacheScreensAsync();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}

		private async UniTask LoadAndCacheScreensAsync()
		{
			var loadTasks = _loadingScreenReferences
				.AsValueEnumerable()
				.Where(assetRef => assetRef.RuntimeKeyIsValid())
				.Select(assetRef => _trackedAssetLoader.LoadTrackedAsync(assetRef))
				.ToList();

			await UniTask.WhenAll(loadTasks);
		}
	}
}
