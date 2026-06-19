using EFK2.Features.Player.PlayerData.Readers;
using EFK2.Features.Player.PlayerData.Writers;
using UnityEngine;

namespace EFK2.Features.Player.Abilities
{
	public sealed class PlayerDynamicFovKickAbility : IPlayerAbility
	{
		private float _frequency;

		private readonly bool _runEnabled;
		private readonly bool _fovKickEnabled;

		private readonly float _fovKickFrequency;
		private readonly float _startFrequency;
		private readonly float _startFieldOfView;
		private readonly float _fieldOfView;
		private readonly float _fovKickSpeed;

		private readonly Camera _mainCamera;

		private readonly IPlayerRunReader _playerRunReader;
		private readonly IFrequencyWriter _frequencyWriter;
		private readonly IRunKeyPressedReader _runKeyPressedReader;

		public PlayerDynamicFovKickAbility(Camera mainCamera, IPlayerRunReader playerRunReader, IFrequencyWriter frequencyWriter,
			IRunKeyPressedReader runKeyPressedReader, bool runEnabled, bool fovKickEnabled, float fovKickFrequency,
			float startFrequency, float startFieldOfView, float fieldOfView, float fovKickSpeed)
		{
			_mainCamera = mainCamera;
			_playerRunReader = playerRunReader;
			_frequencyWriter = frequencyWriter;
			_runKeyPressedReader = runKeyPressedReader;
			_runEnabled = runEnabled;
			_fovKickEnabled = fovKickEnabled;
			_fovKickFrequency = fovKickFrequency;
			_startFrequency = startFrequency;
			_fieldOfView = fieldOfView;
			_fovKickSpeed = fovKickSpeed;
			_startFieldOfView = startFieldOfView;
		}

		public void Execute(float deltaTime)
		{
			if (_fovKickEnabled == false)
				return;

			ChangeStateFOVKick(deltaTime);
		}

		private void ChangeStateFOVKick(float deltaTime)
		{
			bool runCondition = _runKeyPressedReader.IsRunKeyPressed && _playerRunReader.CanPlayerRun && _runEnabled;

			float fieldOfView = runCondition ? _fieldOfView : _startFieldOfView;

			_frequency = runCondition ? _fovKickFrequency : _startFrequency;

			_frequencyWriter.SetFrequency(_frequency);

			_mainCamera.fieldOfView = Mathf.Lerp(_mainCamera.fieldOfView, fieldOfView, _fovKickSpeed * deltaTime);
		}
	}
}
