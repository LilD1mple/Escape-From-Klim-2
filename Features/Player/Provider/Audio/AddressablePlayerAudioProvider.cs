using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Player.Provider.Audio.Interfaces;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Provider.Audio
{
	public sealed class AddressablePlayerAudioProvider : IPlayerAudioLoader, IPlayerAudioReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<AudioClip> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<AudioClip> _trackedAssetReleaser;

		[Inject]
		public AddressablePlayerAudioProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<AudioClip>(assetProviderFactory.GetLoader<AudioClip>(), assetProviderFactory.GetDisposer<AudioClip>());

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<AudioClip> LoadAudioAsync(AssetReferenceT<AudioClip> audioReference)
		{
			var loadedClip = await _trackedAssetLoader.LoadTrackedAsync(audioReference);

			return loadedClip ?? null;
		}

		public void ReleaseAllAudios()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
