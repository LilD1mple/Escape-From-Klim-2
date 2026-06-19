using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Spawning.Pooling.Providers.Interfaces
{
	public interface IPoolPresetLoader
	{
		UniTask<PoolPreset> LoadPresetAsync(AssetReferenceT<PoolPreset> poolReference);
	}
}
