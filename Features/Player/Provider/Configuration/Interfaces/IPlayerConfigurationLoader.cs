using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Player.Provider.Configuration.Interfaces
{
	public interface IPlayerConfigurationLoader
	{
		UniTask<PlayerConfiguration> LoadConfigurationAsync(AssetReferenceT<PlayerConfiguration> configurationReference);
	}
}
