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
	public sealed class AddressableSpeakerSpriteProvider : ISpeakerSpriteLoader, ISpeakerSpriteReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<Sprite> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<Sprite> _trackedAssetReleaser;

		[Inject]
		public AddressableSpeakerSpriteProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<Sprite>(assetProviderFactory.GetLoader<Sprite>(), assetProviderFactory.GetDisposer<Sprite>(), cachePolicy: CachePolicy.Temporary);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<Sprite> LoadSpriteAsync(AssetReferenceSprite spriteReference)
		{
			var sprite = await _trackedAssetLoader.LoadTrackedAsync(spriteReference);

			return sprite ?? null;
		}

		public void ReleaseAllSprites()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
