using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Player.Shake.Provider.Interfaces
{
	public interface IShakePresetLoader
	{
		UniTask<CameraShakePreset> LoadPresetAsync(AssetReferenceT<CameraShakePreset> presetReference);
	}
}
