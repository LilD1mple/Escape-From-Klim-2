using UnityEngine;

namespace EFK2.Features.Dialogs.Audio.Interfaces
{
	public interface IDialogAudioService
	{
		void PlayClip(AudioClip clip);
		void StopClip();
		void Pause();
		void UnPause();
	}
}