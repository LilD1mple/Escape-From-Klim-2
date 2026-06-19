using System;
using UnityEngine;

namespace EFK2.Features.Audio.Music.Interfaces
{
	public interface IMusicPlayer
	{
		event Action<AudioClip> OnTrackChanged;
		void PlayPlaylist(PlaylistModel playlist);
		void PlaySingleTrack(AudioClip clip);
		void Stop();
	}
}