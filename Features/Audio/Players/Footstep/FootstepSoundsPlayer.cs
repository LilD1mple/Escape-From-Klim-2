using Cysharp.Threading.Tasks;
using EFK2.Features.Audio.Player.Footstep.Interfaces;
using EFK2.Features.Audio.Player.SFX.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace EFK2.Features.Audio.Player.Footstep
{
	public sealed class FootstepSoundsPlayer : IFootstepSoundsPlayer
	{
		private int _currentClipStep;

		private bool _canPlayFootStepSounds = true;

		private readonly bool _randomPitchSoundEnabled;

		private readonly float _minPitch;
		private readonly float _maxPitch;
		private readonly float _delayFootStepSoundsOnRun;
		private readonly float _footStepSoundsDelay;

		private readonly Transform _playerTransform;
		private readonly List<AudioClip> _footStepClips;

		private readonly ISFXPlayer _sfxPlayer;

		private readonly Func<bool> _soundsDelayLengthPredicate;

		public FootstepSoundsPlayer(
			ISFXPlayer sfxPlayer, Transform playerTransform, List<AudioClip> footStepClips, Func<bool> soundsDelayLengthPredicate,
			bool randomPitchSoundEnabled, float minPitch, float maxPitch, float delayFootStepSoundsOnRun,
			float footStepSoundsDelay)
		{
			_sfxPlayer = sfxPlayer;
			_playerTransform = playerTransform;
			_footStepClips = footStepClips;
			_soundsDelayLengthPredicate = soundsDelayLengthPredicate;
			_randomPitchSoundEnabled = randomPitchSoundEnabled;
			_minPitch = minPitch;
			_maxPitch = maxPitch;
			_delayFootStepSoundsOnRun = delayFootStepSoundsOnRun;
			_footStepSoundsDelay = footStepSoundsDelay;
		}

		public void PlayFootStepSounds()
		{
			if (_canPlayFootStepSounds == false || _footStepClips == null || _footStepClips.Count == 0)
				return;

			AudioClip clipToPlay = _footStepClips[_currentClipStep];

			float pitch = _randomPitchSoundEnabled ? Random.Range(_minPitch, _maxPitch) : 1f;

			_sfxPlayer.PlayAtPoint(clipToPlay, _playerTransform.position, pitch);

			FootStepDelay().Forget();
		}

		private async UniTaskVoid FootStepDelay()
		{
			_canPlayFootStepSounds = false;

			await UniTask.Delay(TimeSpan.FromSeconds(_soundsDelayLengthPredicate.Invoke() ? _delayFootStepSoundsOnRun : _footStepSoundsDelay));

			_canPlayFootStepSounds = true;

			_currentClipStep++;

			if (_currentClipStep > _footStepClips.Count - 1)
				_currentClipStep = 0;
		}
	}
}
