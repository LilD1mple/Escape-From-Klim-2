using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Player.Shake.Provider.Interfaces;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Shake.Provider
{
	public sealed class AddressableShakePresetProvider : IShakePresetLoader, IShakePresetReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<CameraShakePreset> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<CameraShakePreset> _trackedAssetReleaser;

		[Inject]
		public AddressableShakePresetProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<CameraShakePreset>(assetProviderFactory.GetLoader<CameraShakePreset>(), assetProviderFactory.GetDisposer<CameraShakePreset>(), TrackingPolicy.TrackLastOnly);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<CameraShakePreset> LoadPresetAsync(AssetReferenceT<CameraShakePreset> presetReference)
		{
			var shakePreset = await _trackedAssetLoader.LoadTrackedAsync(presetReference);

			return shakePreset ?? null;
		}

		public void ReleaseCurrentPreset()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
