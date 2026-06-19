using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Dialogs.Provider.Interfaces
{
	public interface IDialogAudioLoader
	{
		UniTask<AudioClip> LoadClipAsync(AssetReferenceT<AudioClip> clipReference);
	}
}
