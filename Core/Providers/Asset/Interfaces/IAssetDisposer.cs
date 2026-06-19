using UnityEngine.AddressableAssets;

namespace EFK2.Core.Providers.Asset.Interfaces
{
	public interface IAssetDisposer<T> where T : UnityEngine.Object
	{
		void ReleaseAsset(AssetReferenceT<T> reference);
		void ReleaseAsset(string key);
	}
}
