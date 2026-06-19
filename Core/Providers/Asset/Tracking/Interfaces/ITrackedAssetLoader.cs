using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;

namespace EFK2.Core.Providers.Asset.Tracking.Interfaces
{
	public interface ITrackedAssetLoader<T> where T : UnityEngine.Object
	{
		UniTask<T> LoadTrackedAsync(AssetReferenceT<T> reference);
		UniTask<T> LoadTrackedAsync(string key);
	}
}
