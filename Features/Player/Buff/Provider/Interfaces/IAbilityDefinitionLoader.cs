using Cysharp.Threading.Tasks;
using EFK2.Features.Player.Buff.Data;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Player.Buff.Provider.Interfaces
{
	public interface IAbilityDefinitionLoader
	{
		UniTask<AbilityDefinition> LoadAbilityModel(AssetReferenceT<AbilityDefinition> definitionReference);
	}
}
