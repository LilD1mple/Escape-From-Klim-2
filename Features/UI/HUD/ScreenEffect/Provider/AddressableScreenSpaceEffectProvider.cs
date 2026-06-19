using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.UI.HUD.ScreenEffect.Data;
using EFK2.Features.UI.HUD.ScreenEffect.Provider.Interfaces;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.UI.HUD.ScreenEffect.Provider
{
	public sealed class AddressableScreenSpaceEffectProvider : IScreenSpaceEffectLoader, IScreenSpaceEffectReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<ScreenSpaceEffectDefinition> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<ScreenSpaceEffectDefinition> _trackedAssetReleaser;

		[Inject]
		public AddressableScreenSpaceEffectProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<ScreenSpaceEffectDefinition>(assetProviderFactory.GetLoader<ScreenSpaceEffectDefinition>(), assetProviderFactory.GetDisposer<ScreenSpaceEffectDefinition>());

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<ScreenSpaceEffectDefinition> LoadScreenEffectAsync(AssetReferenceT<ScreenSpaceEffectDefinition> effectReference)
		{
			var loadedEffect = await _trackedAssetLoader.LoadTrackedAsync(effectReference);

			return loadedEffect ?? null;
		}

		public void ReleaseAllEffects()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
