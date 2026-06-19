using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Progression.Provider.Interfaces;
using System;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Progression.Provider
{
	public sealed class ProgressSpiteProvider : IProgressSpriteLoader, IProgressSpriteReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<Sprite> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<Sprite> _trackedAssetReleaser;

		[Inject]
		public ProgressSpiteProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<Sprite>(assetProviderFactory.GetLoader<Sprite>(), assetProviderFactory.GetDisposer<Sprite>(), cachePolicy: CachePolicy.Temporary);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<Sprite> LoadSpriteAsync(string spriteKey)
		{
			var loadedSprite = await _trackedAssetLoader.LoadTrackedAsync(spriteKey);

			return loadedSprite ?? null;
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
