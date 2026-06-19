using EFK2.Features.Dialogs.Audio.Interfaces;
using UnityEngine;

namespace EFK2.Features.Dialogs.Audio
{
	public sealed class DialogAudioService : IDialogAudioService
	{
		private readonly AudioSource _audioSource;

		public DialogAudioService(AudioSource audioSource)
		{
			_audioSource = audioSource;
		}

		public void PlayClip(AudioClip clip)
		{
			if (CheckAudioSourceForDestroy())
				return;

			_audioSource.clip = clip;

			_audioSource.Play();
		}

		public void StopClip()
		{
			if (CheckAudioSourceForDestroy())
				return;

			_audioSource.Stop();
		}

		public void Pause()
		{
			if (CheckAudioSourceForDestroy())
				return;

			_audioSource.Pause();
		}

		public void UnPause()
		{
			if (CheckAudioSourceForDestroy())
				return;

			_audioSource.UnPause();
		}

		private bool CheckAudioSourceForDestroy()
		{
			return _audioSource == null;
		}
	}
}