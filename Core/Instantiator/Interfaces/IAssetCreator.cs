using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Core.Instantiate.Interfaces
{
	public interface IAssetCreator
	{
		UniTask<GameObject> InstantiateAsync(AssetReferenceGameObject reference, Transform parent = null, bool track = true, InstantiationContext context = InstantiationContext.Local);
	}
}
