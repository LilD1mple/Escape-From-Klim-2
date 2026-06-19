using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Player.Buff.Data;
using EFK2.Features.Player.Buff.Provider.Interfaces;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Buff.Provider
{
	public sealed class AddressableAbilityProvider : IAbilityDefinitionLoader, IAbilityDefinitionReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<AbilityDefinition> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<AbilityDefinition> _trackedAssetReleaser;

		[Inject]
		public AddressableAbilityProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<AbilityDefinition>(assetProviderFactory.GetLoader<AbilityDefinition>(), assetProviderFactory.GetDisposer<AbilityDefinition>(), TrackingPolicy.TrackLastOnly, CachePolicy.Temporary);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<AbilityDefinition> LoadAbilityModel(AssetReferenceT<AbilityDefinition> definitionReference)
		{
			var abilityEffect = await _trackedAssetLoader.LoadTrackedAsync(definitionReference);

			return abilityEffect ?? null;
		}

		public void ReleaseCurrentDefinition()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
