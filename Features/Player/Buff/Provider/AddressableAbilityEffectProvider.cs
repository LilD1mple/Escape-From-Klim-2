using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Player.Buff.Data.Effects;
using EFK2.Features.Player.Buff.Provider.Interfaces;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Buff.Provider
{
	public sealed class AddressableAbilityEffectProvider : IAbilityEffectLoader, IAbilityEffectReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<AbilityEffect> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<AbilityEffect> _trackedAssetReleaser;

		[Inject]
		public AddressableAbilityEffectProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<AbilityEffect>(assetProviderFactory.GetLoader<AbilityEffect>(), assetProviderFactory.GetDisposer<AbilityEffect>(), TrackingPolicy.TrackAll, CachePolicy.Temporary);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<AbilityEffect> LoadAbilityEffectAsync(AssetReferenceT<AbilityEffect> abilityEffectReference)
		{
			var abilityEffect = await _trackedAssetLoader.LoadTrackedAsync(abilityEffectReference);

			return abilityEffect ?? null;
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
