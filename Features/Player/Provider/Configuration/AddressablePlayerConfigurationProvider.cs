using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Player.Provider.Configuration.Interfaces;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Provider.Configuration
{
	public sealed class AddressablePlayerConfigurationProvider : IPlayerConfigurationLoader, IPlayerConfigurationReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<PlayerConfiguration> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<PlayerConfiguration> _trackedAssetReleaser;

		[Inject]
		public AddressablePlayerConfigurationProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<PlayerConfiguration>(assetProviderFactory.GetLoader<PlayerConfiguration>(), assetProviderFactory.GetDisposer<PlayerConfiguration>(), TrackingPolicy.TrackLastOnly);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<PlayerConfiguration> LoadConfigurationAsync(AssetReferenceT<PlayerConfiguration> configurationReference)
		{
			var config = await _trackedAssetLoader.LoadTrackedAsync(configurationReference);

			return config ?? null;
		}

		public void ReleaseCurrentConfiguration()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
