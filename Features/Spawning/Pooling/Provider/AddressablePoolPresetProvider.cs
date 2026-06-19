using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Spawning.Pooling.Providers.Interfaces;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Spawning.Pooling.Providers
{
	public sealed class AddressablePoolPresetProvider : IPoolPresetLoader, IPoolPresetReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<PoolPreset> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<PoolPreset> _trackedAssetReleaser;

		[Inject]
		public AddressablePoolPresetProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<PoolPreset>(assetProviderFactory.GetLoader<PoolPreset>(), assetProviderFactory.GetDisposer<PoolPreset>(), TrackingPolicy.TrackAll, CachePolicy.Temporary);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<PoolPreset> LoadPresetAsync(AssetReferenceT<PoolPreset> poolReference)
		{
			var loadedPool = await _trackedAssetLoader.LoadTrackedAsync(poolReference);

			return loadedPool ?? null;
		}

		public void ReleasePoolPreset(PoolPreset preset)
		{
			_trackedAssetReleaser.ReleaseTrackedAsset(preset);
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
