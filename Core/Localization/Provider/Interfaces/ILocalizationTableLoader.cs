using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;

namespace EFK2.Core.Localization.Provider.Interfaces
{
	public interface ILocalizationTableLoader
	{
		UniTask<LocalizationTable> LoadTableAsync(AssetReferenceT<LocalizationTable> localizationReference);
	}
}
