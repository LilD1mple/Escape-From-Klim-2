using Cysharp.Threading.Tasks;
using EFK2.Core.Localization.Provider.Interfaces;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Core.Localization.Provider
{
	public sealed class AddressableLocalizationTableProvider : ILocalizationTableLoader, ILocalizationTableReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<LocalizationTable> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<LocalizationTable> _trackedAssetReleaser;

		[Inject]
		public AddressableLocalizationTableProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<LocalizationTable>(assetProviderFactory.GetLoader<LocalizationTable>(), assetProviderFactory.GetDisposer<LocalizationTable>(), TrackingPolicy.TrackLastOnly);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<LocalizationTable> LoadTableAsync(AssetReferenceT<LocalizationTable> localizationReference)
		{
			var localizationTable = await _trackedAssetLoader.LoadTrackedAsync(localizationReference);

			return localizationTable ?? null;
		}

		public void ReleaseCurrentTable()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
