using Cysharp.Threading.Tasks;
using EFK2.Features.Player.Buff.Data;
using EFK2.Features.Player.Buff.Data.Models;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Player.Buff.Builder.Interfaces
{
	public interface IAbilityModelBuilder
	{
		UniTask<AbilityModel> BuildModelAsync(AssetReferenceT<AbilityDefinition> definitionReference);
	}
}
