using System;
using UnityEngine.AddressableAssets;

namespace EFK2.Core.Providers.Asset.Tracking.Interfaces
{
	public interface ITrackedAssetReleaser<T> : IDisposable where T : UnityEngine.Object
	{
		bool ReleaseTrackedAsset(T assetInstance);
		bool ReleaseTrackedAsset(AssetReferenceT<T> reference);
		bool ReleaseTrackedAsset(string key);
		void ReleaseAllTracked();
	}
}
