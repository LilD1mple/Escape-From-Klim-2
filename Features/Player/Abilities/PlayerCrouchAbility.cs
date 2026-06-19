using EFK2.Features.Player.PlayerData.Readers;
using EFK2.Features.Player.PlayerData.Writers;
using UnityEngine;

namespace EFK2.Features.Player.Abilities
{
	public sealed class PlayerCrouchAbility : IPlayerAbility
	{
		private float _currentHeight;

		private readonly bool _crouchEnabled;

		private readonly float _crouchHeight;
		private readonly float _startHeight;
		private readonly float _crouchTransitionSpeed;

		private readonly Vector3 _startCameraPosition;

		private readonly Transform _cameraHolder;
		private readonly CharacterController _characterController;

		private readonly IHeightWriter _heightWriter;
		private readonly ICrouchingKeyPressedReader _crouchingKeyPressedReader;

		public PlayerCrouchAbility(
			Transform cameraHolder, CharacterController characterController, IHeightWriter heightWriter,
			ICrouchingKeyPressedReader crouchingKeyPressedReader, Vector3 startCameraPosition, bool crouchEnabled,
			float crouchHeight, float startHeight, float crouchTransitionSpeed)
		{
			_heightWriter = heightWriter;
			_crouchingKeyPressedReader = crouchingKeyPressedReader;
			_cameraHolder = cameraHolder;
			_characterController = characterController;
			_crouchEnabled = crouchEnabled;
			_crouchHeight = crouchHeight;
			_startHeight = startHeight;
			_crouchTransitionSpeed = crouchTransitionSpeed;
			_startCameraPosition = startCameraPosition;
		}

		public void Execute(float deltaTime)
		{
			ApplyCrouching(deltaTime);
		}

		private void ApplyCrouching(float deltaTime)
		{
			if (_crouchEnabled == false)
				return;

			float heightTarget = _crouchingKeyPressedReader.IsCrouchKeyPressed ? _crouchHeight : _startHeight;

			_currentHeight = Mathf.Lerp(_currentHeight, heightTarget, _crouchTransitionSpeed * deltaTime);

			_heightWriter.SetHeight(_currentHeight);

			Vector3 halfHeightDifference = new Vector3(0f, (_startHeight - _currentHeight) / 2, 0f);
			Vector3 newCameraPosition = _startCameraPosition - halfHeightDifference;

			_cameraHolder.transform.localPosition = newCameraPosition;
			_characterController.height = _currentHeight;
		}
	}
}
