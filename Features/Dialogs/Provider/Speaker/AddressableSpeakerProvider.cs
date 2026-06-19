using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Dialogs.Data.Character;
using EFK2.Features.Dialogs.Provider.Interfaces;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Dialogs.Provider
{
	public sealed class AddressableSpeakerProvider : ISpeakerLoader, ISpeakerReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<Speaker> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<Speaker> _trackedAssetReleaser;

		[Inject]
		public AddressableSpeakerProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<Speaker>(assetProviderFactory.GetLoader<Speaker>(), assetProviderFactory.GetDisposer<Speaker>(), TrackingPolicy.TrackAll, CachePolicy.Temporary);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<Speaker> LoadSpeakerAsync(AssetReferenceT<Speaker> speakerReference)
		{
			var speakerAsset = await _trackedAssetLoader.LoadTrackedAsync(speakerReference);

			return speakerAsset ?? null;
		}

		public void ReleaseAllSpeakers()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
