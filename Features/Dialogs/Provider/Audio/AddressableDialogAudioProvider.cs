using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Dialogs.Provider.Interfaces;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Dialogs.Provider
{
	public sealed class AddressableDialogAudioProvider : IDialogAudioLoader, IDialogAudioReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<AudioClip> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<AudioClip> _trackedAssetReleaser;

		[Inject]
		public AddressableDialogAudioProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<AudioClip>(assetProviderFactory.GetLoader<AudioClip>(), assetProviderFactory.GetDisposer<AudioClip>(), cachePolicy: CachePolicy.Temporary);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<AudioClip> LoadClipAsync(AssetReferenceT<AudioClip> clipReference)
		{
			var clip = await _trackedAssetLoader.LoadTrackedAsync(clipReference);

			return clip ?? null;
		}

		public void ReleaseClip(AssetReferenceT<AudioClip> clipReference)
		{
			_trackedAssetReleaser.ReleaseTrackedAsset(clipReference);
		}

		public void ReleaseAllClips()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
