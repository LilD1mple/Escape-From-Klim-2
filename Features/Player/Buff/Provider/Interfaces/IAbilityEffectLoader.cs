using Cysharp.Threading.Tasks;
using EFK2.Features.Player.Buff.Data.Effects;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Player.Buff.Provider.Interfaces
{
	public interface IAbilityEffectLoader
	{
		UniTask<AbilityEffect> LoadAbilityEffectAsync(AssetReferenceT<AbilityEffect> abilityEffectReference);
	}
}
