using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Spawning.Pooling.Interfaces
{
	public interface IObjectPoolService
	{
		UniTask PrewarmPoolAsync(AssetReferenceGameObject prefabRef, int prewarmCount, int capacity);
		void ClearAllPools();
	}
}
