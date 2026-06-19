using UnityEngine;

namespace EFK2.Features.Audio.Player.SFX.Interfaces
{
	public interface ISFXPlayer
	{
		void PlayAtPoint(AudioClip clip, Vector3 position, float pitch);
		void PlayAtPoint(AudioClip clip, Vector3 position, float minDistance, float maxDistance);
		void Play2D(AudioClip clip);
	}
}
