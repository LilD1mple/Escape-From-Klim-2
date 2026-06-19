using EFK2.Features.Player.PlayerData.Readers;
using EFK2.Features.Player.PlayerData.Writers;
using System;

namespace EFK2.Features.Player.PlayerData
{
	public sealed class PlayerAbilitiesDataProvider : IFrequencyWriter, IStaminaWriter, IHeightWriter, IFrequencyReader,
		IPlayerRunReader, ICrouchingReader, IRunKeyPressedReader, ICrouchingKeyPressedReader, IInteractKeyPressedReader, IJumpKeyPressedReader
	{
		private bool _isRunKeyPressed = false;
		private bool _isJumpKeyPressed = false;
		private bool _isCrouchKeyPressed = false;
		private bool _isInteractKeyPressed = false;

		private float _currentStaminaCount;
		private float _currentHeight;
		private float _frequency;

		private readonly float _startHeight;

		private const float MinStamina = 0f;
		private const float MinCrouchHeight = .3f;

		public PlayerAbilitiesDataProvider(float startHeight)
		{
			_startHeight = startHeight;
		}

		public float Frequency => _frequency;

		public bool CanPlayerRun => _currentStaminaCount > MinStamina && IsCrouching == false;

		public bool IsCrouching => _startHeight - _currentHeight > MinCrouchHeight;

		public bool IsRunKeyPressed => _isRunKeyPressed;

		public bool IsJumpKeyPressed => _isJumpKeyPressed;

		public bool IsCrouchKeyPressed => _isCrouchKeyPressed;

		public bool IsInteractKeyPressed => _isInteractKeyPressed;

		public void SetHeight(float newHeight)
		{
			if (newHeight <= 0f)
				throw new ArgumentOutOfRangeException(nameof(newHeight));

			_currentHeight = newHeight;
		}

		public void SetStaminaCount(float staminaCount)
		{
			if (staminaCount < 0f)
				throw new ArgumentOutOfRangeException(nameof(staminaCount));

			_currentStaminaCount = staminaCount;
		}

		public void SetFrequency(float frequency)
		{
			if (frequency < 0f)
				throw new ArgumentOutOfRangeException(nameof(frequency));

			_frequency = frequency;
		}

		public void SetRunKeyPressed(bool runKeyPressed)
		{
			_isRunKeyPressed = runKeyPressed;
		}

		public void SetJumpKeyPressed(bool jumpKeyPressed)
		{
			_isJumpKeyPressed = jumpKeyPressed;
		}

		public void SetCrouchKeyPressed(bool crouchKeyPressed)
		{
			_isCrouchKeyPressed = crouchKeyPressed;
		}

		public void SetInteractKeyPressed(bool interactKeyPressed)
		{
			_isInteractKeyPressed = interactKeyPressed;
		}
	}
}
