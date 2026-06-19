using EFK2.Features.Audio.Player.Footstep.Interfaces;
using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using EFK2.Features.Player.PlayerData.Readers;
using UnityEngine;

namespace EFK2.Features.Player.Abilities
{
	public sealed class PlayerMovementAbility : IPlayerAbility
	{
		private float _characterVelocityY;

		private Vector3 _characterVelocity;

		private readonly bool _runEnabled;
		private readonly bool _jumpEnabled;
		private readonly bool _footStepSoundsEnabled;

		private readonly float _minMoveFootStepMagnitude;
		private readonly float _playerWalkSpeed;
		private readonly float _runSpeed;
		private readonly float _crouchSpeed;
		private readonly float _jumpSpeed;
		private readonly float _gravityDownForce;

		private readonly CharacterController _characterController;
		private readonly Transform _playerTransform;

		private readonly IPlayerRunReader _playerRunReader;
		private readonly ICrouchingReader _crouchingReader;
		private readonly IRunKeyPressedReader _runKeyPressedReader;
		private readonly IJumpKeyPressedReader _jumpKeyPressedReader;

		private readonly IFootstepSoundsPlayer _footstepSoundsPlayer;
		private readonly IKeyboardInputService _keyboardInputService;

		private const float NonJumpSpeed = 0f;

		public PlayerMovementAbility(CharacterController characterController, Transform playerTransform, IPlayerRunReader playerRunReader,
			ICrouchingReader crouchingReader, IRunKeyPressedReader runKeyPressedReader,
			IJumpKeyPressedReader jumpKeyPressedReader, IFootstepSoundsPlayer footstepSoundsPlayer,
			IKeyboardInputService keyboardInputService, bool runEnabled, bool jumpEnabled, bool footStepSoundsEnabled,
			float runSpeed, float walkSpeed, float crouchSpeed, float jumpSpeed, float gravityDownForce,
			float minMoveFootStepMagnitude)
		{
			_footstepSoundsPlayer = footstepSoundsPlayer;
			_characterController = characterController;
			_keyboardInputService = keyboardInputService;
			_playerTransform = playerTransform;
			_playerRunReader = playerRunReader;
			_crouchingReader = crouchingReader;
			_runKeyPressedReader = runKeyPressedReader;
			_jumpKeyPressedReader = jumpKeyPressedReader;
			_runEnabled = runEnabled;
			_jumpEnabled = jumpEnabled;
			_footStepSoundsEnabled = footStepSoundsEnabled;
			_runSpeed = runSpeed;
			_minMoveFootStepMagnitude = minMoveFootStepMagnitude;
			_gravityDownForce = gravityDownForce;
			_playerWalkSpeed = walkSpeed;
			_crouchSpeed = crouchSpeed;
			_jumpSpeed = jumpSpeed;
		}

		public void Execute(float deltaTime)
		{
			HandleCharacterMovement(deltaTime);
		}

		private void HandleCharacterMovement(float deltaTime)
		{
			float playerSpeed = _runKeyPressedReader.IsRunKeyPressed && _playerRunReader.CanPlayerRun && _runEnabled
				? _runSpeed
				: _playerWalkSpeed;

			if (_crouchingReader.IsCrouching)
				playerSpeed = _crouchSpeed;

			Vector2 currentInput = _keyboardInputService.GetMoveInput() * playerSpeed;

			_characterVelocityY = _characterVelocity.y;
			_characterVelocity = (_playerTransform.TransformDirection(Vector3.forward) * currentInput.x)
				+ (_playerTransform.TransformDirection(Vector3.right) * currentInput.y);

			_characterVelocity.y = _characterVelocityY;

			if (_characterController.isGrounded && _jumpEnabled)
				_characterVelocity.y = _jumpKeyPressedReader.IsJumpKeyPressed ? _jumpSpeed : NonJumpSpeed;

			if (_characterController.isGrounded == false)
				_characterVelocity.y -= _gravityDownForce * deltaTime;

			if (_footStepSoundsEnabled && _characterVelocity.magnitude >= _minMoveFootStepMagnitude && _characterController.isGrounded)
				_footstepSoundsPlayer.PlayFootStepSounds();

			_characterController.Move(_characterVelocity * deltaTime);
		}
	}
}
