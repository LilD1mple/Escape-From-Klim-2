using Cysharp.Threading.Tasks;
using EFK2.Features.Audio.Player.SFX.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Audio.Player.SFX
{
	public sealed class SFXPlayer : ISFXPlayer
	{
		private readonly AssetReferenceGameObject _sfxPrefabRef;

		private readonly IPoolObjectSpawner _spawner;
		private readonly IPoolObjectDespawner _despawner;

		[Inject]
		public SFXPlayer(IPoolObjectSpawner spawner, IPoolObjectDespawner despawner, AssetReferenceGameObject sfxPrefabRef)
		{
			_spawner = spawner;
			_despawner = despawner;
			_sfxPrefabRef = sfxPrefabRef;
		}

		public void PlayAtPoint(AudioClip clip, Vector3 position, float pitch)
		{
			if (clip == null)
				return;

			SpawnAndPlaySoundAsync(clip, position, pitch: pitch).Forget();
		}

		public void PlayAtPoint(AudioClip clip, Vector3 position, float minDistance, float maxDistance)
		{
			if (clip == null)
				return;

			SpawnAndPlaySoundAsync(clip, position, minDistance: minDistance, maxDistance: maxDistance).Forget();
		}

		public void Play2D(AudioClip clip)
		{
			if (clip == null)
				return;

			SpawnAndPlaySoundAsync(clip, Vector3.zero, spatialBlend: 0f).Forget();
		}

		private async UniTaskVoid SpawnAndPlaySoundAsync(
			AudioClip clip, Vector3 position, float spatialBlend = 1f, float pitch = 1f, float minDistance = 2f,
			float maxDistance = 20f)
		{
			AudioSource audioSource = await _spawner.SpawnAsync<AudioSource>(_sfxPrefabRef, position, Quaternion.identity);

			if (audioSource == null)
				return;

			audioSource.clip = clip;
			audioSource.spatialBlend = spatialBlend;
			audioSource.pitch = pitch;
			audioSource.rolloffMode = AudioRolloffMode.Logarithmic;
			audioSource.minDistance = minDistance;
			audioSource.maxDistance = maxDistance;

			audioSource.Play();

			_despawner.Despawn(audioSource.gameObject, clip.length);
		}
	}
}
