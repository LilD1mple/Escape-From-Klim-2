using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Player.Buff.Provider.Icon.Interfaces;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Buff.Provider.Icon
{
	public sealed class AddressableAbilityIconProvider : IAbilityIconLoader, IAbilityIconReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<Sprite> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<Sprite> _trackedAssetReleaser;

		[Inject]
		public AddressableAbilityIconProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<Sprite>(assetProviderFactory.GetLoader<Sprite>(), assetProviderFactory.GetDisposer<Sprite>());

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<Sprite> LoadAbilityIconAsync(AssetReferenceSprite spriteReference)
		{
			var loadedSprite = await _trackedAssetLoader.LoadTrackedAsync(spriteReference);

			return loadedSprite ?? null;
		}

		public void ReleaseAllIcons()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
