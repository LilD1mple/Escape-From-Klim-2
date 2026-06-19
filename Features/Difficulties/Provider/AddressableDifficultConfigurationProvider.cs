using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Difficulties.Data;
using EFK2.Features.Difficulties.Provider.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;
using ZLinq;

namespace EFK2.Features.Difficulties.Provider
{
	public sealed class AddressableDifficultConfigurationProvider : IDifficultConfigurationLoader, IDifficultConfigurationReleaser, IDisposable
	{
		private readonly List<DifficultReferencesMapping> _difficultReferencesMappings;

		private readonly ITrackedAssetLoader<DifficultLevelConfiguration> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<DifficultLevelConfiguration> _trackedAssetReleaser;

		[Inject]
		public AddressableDifficultConfigurationProvider(IAssetProviderFactory assetProviderFactory, List<DifficultReferencesMapping> difficultReferencesMappings)
		{
			var sessionCache = new AssetSessionCache<DifficultLevelConfiguration>(assetProviderFactory.GetLoader<DifficultLevelConfiguration>(), assetProviderFactory.GetDisposer<DifficultLevelConfiguration>(), TrackingPolicy.TrackLastOnly);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
			_difficultReferencesMappings = difficultReferencesMappings;
		}

		public async UniTask<DifficultLevelConfiguration> LoadDifficultAsync(string difficultName)
		{
			AssetReferenceT<DifficultLevelConfiguration> difficultReference = _difficultReferencesMappings
				.AsValueEnumerable()
				.FirstOrDefault(d => d.DifficultName == difficultName)
				?.DifficultReference;

			var config = await _trackedAssetLoader.LoadTrackedAsync(difficultReference);

			return config ?? null;
		}

		public void ReleaseCurrentDifficult()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}

	[Serializable]
	public sealed class DifficultReferencesMapping
	{
		[SerializeField] private string _difficultName;
		[SerializeField] private AssetReferenceT<DifficultLevelConfiguration> _difficultReference;

		public string DifficultName => _difficultName;
		public AssetReferenceT<DifficultLevelConfiguration> DifficultReference => _difficultReference;
	}
}
