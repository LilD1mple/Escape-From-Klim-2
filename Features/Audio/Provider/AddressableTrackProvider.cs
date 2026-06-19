using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Audio.Providers.Interfaces;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Audio.Providers
{
	public sealed class AddressableTrackProvider : ITrackLoader, ITrackReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<AudioClip> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<AudioClip> _trackedAssetReleaser;

		[Inject]
		public AddressableTrackProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<AudioClip>(assetProviderFactory.GetLoader<AudioClip>(), assetProviderFactory.GetDisposer<AudioClip>(), TrackingPolicy.TrackLastOnly, CachePolicy.Temporary);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<AudioClip> LoadAudioTrackAsync(AssetReferenceT<AudioClip> trackReference)
		{
			var track = await _trackedAssetLoader.LoadTrackedAsync(trackReference);

			return track ?? null;
		}

		public void ReleaseCurrentTrack()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
