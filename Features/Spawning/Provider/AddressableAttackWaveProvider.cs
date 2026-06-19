using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.GameFlow.LevelManagment;
using EFK2.Features.Spawning.Provider.Interfaces;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Spawning.Provider
{
	public sealed class AddressableAttackWaveProvider : IAttackWaveLoader, IAttackWaveReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<AttackWave> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<AttackWave> _trackedAssetReleaser;

		[Inject]
		public AddressableAttackWaveProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<AttackWave>(assetProviderFactory.GetLoader<AttackWave>(), assetProviderFactory.GetDisposer<AttackWave>(), TrackingPolicy.TrackAll, CachePolicy.Temporary);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<AttackWave> LoadWaveAsync(AssetReferenceT<AttackWave> waveReference)
		{
			var loadedAttackWave = await _trackedAssetLoader.LoadTrackedAsync(waveReference);

			return loadedAttackWave ?? null;
		}

		public void ReleaseWave(AttackWave attackWave)
		{
			_trackedAssetReleaser.ReleaseTrackedAsset(attackWave);
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
