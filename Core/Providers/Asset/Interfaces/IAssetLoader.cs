using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Handle.Interfaces;
using UnityEngine.AddressableAssets;

namespace EFK2.Core.Providers.Asset.Interfaces
{
	public interface IAssetLoader<T> where T : UnityEngine.Object
	{
		UniTask<IAssetHandle<T>> LoadAssetAsync(AssetReferenceT<T> reference, CachePolicy cachePolicy = CachePolicy.Forever);
		UniTask<IAssetHandle<T>> LoadAssetAsync(string key, CachePolicy cachePolicy = CachePolicy.Forever);
		bool IsAssetLoaded(string key);
	}
}
