using EFK2.Features.Audio.Player.SFX.Interfaces;
using EFK2.Features.Player.Shake;
using EFK2.Features.Player.Shake.Intefaces;
using EFK2.Features.Spawning.Pooling.PoolEvents;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Combat.PostEffects
{
	public abstract class ProjectilePostEffect : MonoBehaviour, ISpawnable
	{
		[Header("Common")]
		[SerializeField] private float _effectDuration;

		[Header("Camera Shake")]
		[SerializeField] private bool _enableShake = false;
		[SerializeField] private ShakeIntensity _shakeIntensity;

		[Header("SFX")]
		[SerializeField] private bool _enableSoundPlayOnAwake = false;
		[SerializeField] private AudioClip _audioClip;
		[SerializeField] private float _minDistance = 2f;
		[SerializeField] private float _maxDistance = 20f;

		private ICameraShakeService _cameraShakeService;
		private ISFXPlayer _sFXPlayer;

		protected float EffectDuration => _effectDuration;

		[Inject]
		public void Construct(ICameraShakeService cameraShakeService, ISFXPlayer sFXPlayer)
		{
			_cameraShakeService = cameraShakeService;
			_sFXPlayer = sFXPlayer;
		}

		public void OnSpawn()
		{
			PlaySoundAtPoint();

			ShakeCamera();

			OnPostEffectStarted();
		}

		private void PlaySoundAtPoint()
		{
			if (_enableSoundPlayOnAwake == false)
				return;

			_sFXPlayer.PlayAtPoint(_audioClip, transform.position, _minDistance, _maxDistance);
		}

		private void ShakeCamera()
		{
			if (_enableShake == false)
				return;

			_cameraShakeService.Shake(_shakeIntensity);
		}

		protected virtual void OnPostEffectStarted() { }
	}
}