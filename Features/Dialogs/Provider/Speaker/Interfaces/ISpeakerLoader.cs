using Cysharp.Threading.Tasks;
using EFK2.Features.Dialogs.Data.Character;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Dialogs.Provider.Interfaces
{
	public interface ISpeakerLoader
	{
		UniTask<Speaker> LoadSpeakerAsync(AssetReferenceT<Speaker> speakerReference);
	}
}
