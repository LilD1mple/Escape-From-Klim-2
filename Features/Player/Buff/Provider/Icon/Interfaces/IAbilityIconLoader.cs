using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Player.Buff.Provider.Icon.Interfaces
{
	public interface IAbilityIconLoader
	{
		UniTask<Sprite> LoadAbilityIconAsync(AssetReferenceSprite spriteReference);
	}
}
