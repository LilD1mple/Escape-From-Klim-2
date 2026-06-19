using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Dialogs.Provider.Interfaces
{
	public interface IDialogAudioReleaser
	{
		void ReleaseClip(AssetReferenceT<AudioClip> clipReference);
		void ReleaseAllClips();
	}
}
