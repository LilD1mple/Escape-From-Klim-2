using EFK2.Features.Player.Inputs.Mouse.Interfaces;
using System;
using UnityEngine;

namespace EFK2.Features.Player.Inputs.Mouse
{
	public sealed class MouseInputService : IMouseInputService, IMouseSensitivityService
	{
		private float _mouseSensitivity = 3f;

		private readonly bool _hideCursor = true;
		private readonly bool _lockCursor = true;

		public IMouseSensitivityService MouseSensitivityService => this;

		public float MouseSensitivity => _mouseSensitivity;

		public float GetMouseLookX()
		{
			return Input.GetAxisRaw(InputConstants.MouseLookX);
		}

		public float GetMouseLookY()
		{
			return Input.GetAxisRaw(InputConstants.MouseLookY);
		}

		public float GetSmoothMouseLookX()
		{
			return Input.GetAxis(InputConstants.MouseLookX);
		}

		public float GetSmoothMouseLookY()
		{
			return Input.GetAxis(InputConstants.MouseLookY);
		}

		public void SetCursorState(bool state)
		{
			Cursor.lockState = state && _lockCursor ? CursorLockMode.None : CursorLockMode.Locked;

			Cursor.visible = state && _hideCursor;
		}

		public void SetMouseSensitivity(float mouseSensitivity)
		{
			AssignNewSensitivity(mouseSensitivity);
		}

		public void ResetSensitivity(float defaultSensitivity)
		{
			AssignNewSensitivity(defaultSensitivity);
		}

		private void AssignNewSensitivity(float mouseSensitivity)
		{
			if (mouseSensitivity <= 0)
				throw new ArgumentOutOfRangeException(nameof(mouseSensitivity));

			_mouseSensitivity = mouseSensitivity;
		}
	}
}