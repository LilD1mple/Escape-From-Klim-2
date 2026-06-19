using Cysharp.Threading.Tasks;
using EFK2.Features.UI.HUD.ScreenEffect.Data;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.UI.HUD.ScreenEffect.Provider.Interfaces
{
	public interface IScreenSpaceEffectLoader
	{
		UniTask<ScreenSpaceEffectDefinition> LoadScreenEffectAsync(AssetReferenceT<ScreenSpaceEffectDefinition> effectReference);
	}
}
