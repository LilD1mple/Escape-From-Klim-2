using EFK2.Features.Player.PlayerData.Readers;
using UnityEngine;

namespace EFK2.Features.Player.Abilities
{
	public sealed class PlayerHeadbobAbility : IPlayerAbility
	{
		private readonly bool _headBobEnabled;

		private readonly float _amplitude;
		private readonly float _toggleSpeed;
		private readonly float _backSpeed;

		private readonly Vector3 _startPosition;

		private readonly Camera _mainCamera;
		private readonly CharacterController _characterController;

		private readonly IFrequencyReader _frequencyReader;

		public PlayerHeadbobAbility(Camera mainCamera, CharacterController characterController, IFrequencyReader frequencyReader,
			Vector3 startPosition, bool headBobEnabled, float amplitude, float toggleSpeed, float backSpeed)
		{
			_mainCamera = mainCamera;
			_characterController = characterController;
			_frequencyReader = frequencyReader;
			_headBobEnabled = headBobEnabled;
			_amplitude = amplitude;
			_toggleSpeed = toggleSpeed;
			_backSpeed = backSpeed;
			_startPosition = startPosition;
		}

		public void Execute(float deltaTime)
		{
			if (_headBobEnabled == false)
				return;

			CheckMotion();

			ResetPosition(deltaTime);
		}

		private void CheckMotion()
		{
			float speed = new Vector3(_characterController.velocity.x, 0f, _characterController.velocity.z).magnitude;

			if (speed < _toggleSpeed || _characterController.isGrounded == false)
				return;

			PlayMotion(FootStepMotion());
		}

		private Vector3 FootStepMotion()
		{
			Vector3 position = Vector3.zero;
			float time = Time.time;

			position.y += Mathf.Sin(time * _frequencyReader.Frequency) * _amplitude;

			position.x += Mathf.Cos(time * _frequencyReader.Frequency / 2) * _amplitude * 2;

			return position;
		}

		private void PlayMotion(Vector3 motion)
		{
			_mainCamera.transform.localPosition += motion;
		}

		private void ResetPosition(float deltaTime)
		{
			if (_mainCamera.transform.localPosition == _startPosition)
				return;

			_mainCamera.transform.localPosition = Vector3.Lerp(_mainCamera.transform.localPosition, _startPosition, _backSpeed * deltaTime);
		}
	}
}
