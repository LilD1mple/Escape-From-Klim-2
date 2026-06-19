using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Spawning.Pooling.Interfaces
{
	public interface IPoolObjectSpawner
	{
		UniTask<GameObject> SpawnAsync(AssetReferenceGameObject prefabRef, Vector3 position, Quaternion rotation, Transform parent = null);
		UniTask<T> SpawnAsync<T>(AssetReferenceGameObject prefabRef, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component;
		UniTask<T> SpawnAsync<T, TArgs>(AssetReferenceGameObject prefabRef, TArgs args, Vector3 position, Quaternion rotation, Transform parent = null) where T : Component;
	}
}
