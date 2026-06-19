using EFK2.Features.Player.Inputs.Mouse.Interfaces;
using UnityEngine;

namespace EFK2.Features.Player.Abilities
{
	public sealed class PlayerLookAbility : IPlayerAbility
	{
		private float _cameraVerticalAngle;

		private readonly float _minRotateY;
		private readonly float _maxRotateY;

		private readonly Camera _mainCamera;
		private readonly Transform _playerTransform;

		private readonly IMouseInputService _mouseInputService;

		public PlayerLookAbility(Transform playerTransform, Camera mainCamera, IMouseInputService mouseInputService, float minRotateY,
						   float maxRotateY)
		{
			_playerTransform = playerTransform;
			_mouseInputService = mouseInputService;
			_minRotateY = minRotateY;
			_maxRotateY = maxRotateY;
			_mainCamera = mainCamera;
		}

		public void Execute(float deltaTime)
		{
			HandleCharacterLook();
		}

		private void HandleCharacterLook()
		{
			float lookX = _mouseInputService.GetMouseLookX();
			float lookY = _mouseInputService.GetMouseLookY();

			float mouseSensitivity = _mouseInputService.MouseSensitivityService.MouseSensitivity;

			_playerTransform.Rotate(new Vector3(0f, lookX * mouseSensitivity, 0f), Space.Self);

			_cameraVerticalAngle -= lookY * mouseSensitivity;

			_cameraVerticalAngle = Mathf.Clamp(_cameraVerticalAngle, _minRotateY, _maxRotateY);

			_mainCamera.transform.localEulerAngles = new Vector3(_cameraVerticalAngle, 0f, 0f);
		}
	}
}
