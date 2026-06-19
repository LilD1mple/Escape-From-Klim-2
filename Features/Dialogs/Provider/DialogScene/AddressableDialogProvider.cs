using Cysharp.Threading.Tasks;
using EFK2.Core.Localization;
using EFK2.Core.Localization.Interfaces;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Dialogs.Data;
using EFK2.Features.Dialogs.Provider.Interfaces;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Dialogs.Provider
{
	public sealed class AddressableDialogProvider : IDialogSceneLoader, IDialogSceneReleaser, IDisposable
	{
		private readonly ILocalizationService _localizationService;

		private readonly ITrackedAssetLoader<DialogScene> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<DialogScene> _trackedAssetReleaser;

		[Inject]
		public AddressableDialogProvider(IAssetProviderFactory assetProviderFactory, ILocalizationService localizationService)
		{
			var sessionCache = new AssetSessionCache<DialogScene>(assetProviderFactory.GetLoader<DialogScene>(), assetProviderFactory.GetDisposer<DialogScene>(), TrackingPolicy.TrackLastOnly, CachePolicy.Temporary);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
			_localizationService = localizationService;
		}

		public async UniTask<DialogScene> LoadDialogSceneAsync(DialogDefinition definition)
		{
			if (definition == null)
			{
				Debug.LogError($"[{nameof(AddressableDialogProvider)}] Не удалось загрузить диалоговую сцену, поскольку языковое определение является null.");
				return null;
			}

			Language currentLanguage = _localizationService.CurrentLanguage;

			AssetReferenceT<DialogScene> sceneReference = definition.GetReferenceForLanguage(currentLanguage);

			var sceneAsset = await _trackedAssetLoader.LoadTrackedAsync(sceneReference);

			return sceneAsset ?? null;
		}

		public void ReleaseCurrentDialog()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
