using EFK2.Features.Player.Inventory.ItemMovement.Calculators.Interfaces;
using EFK2.Features.Player.Inventory.ItemMovement.Interfaces;
using UnityEngine;

namespace EFK2.Features.Player.Inventory.ItemMovement.Calculators
{
	public sealed class SwayCalculator : IHandAnimationEffect
	{
		private Vector3 _finalPosition;
		private Quaternion _finalRotation;

		private readonly float _smooth;
		private readonly float _amount;
		private readonly float _maxAmount;
		private readonly float _rotationSmooth;
		private readonly float _rotationAmount;
		private readonly float _maxRotationAmount;
		private readonly float _rotationMovementMultiplier;

		public SwayCalculator(float smooth, float amount, float maxAmount, float rotationSmooth, float rotationAmount, float maxRotationAmount, float rotationMovementMultiplier)
		{
			_smooth = smooth;
			_amount = amount;
			_maxAmount = maxAmount;
			_rotationSmooth = rotationSmooth;
			_rotationAmount = rotationAmount;
			_maxRotationAmount = maxRotationAmount;
			_rotationMovementMultiplier = rotationMovementMultiplier;
		}

		public Pose Calculate(IHandAnimationDataProvider data, float deltaTime)
		{
			float mouseX = data.MouseInput.x;
			float mouseY = data.MouseInput.y;
			float moveX = data.MoveInput.x;
			float moveY = data.MoveInput.y;

			float movePosX = Mathf.Clamp(-mouseX * _amount, -_maxAmount, _maxAmount);
			float movePosY = Mathf.Clamp(-mouseY * _amount, -_maxAmount, _maxAmount);
			Vector3 targetPosition = new Vector3(movePosX, movePosY, 0);

			float tiltX = Mathf.Clamp(mouseY * _rotationAmount, -_maxRotationAmount, _maxRotationAmount);
			float tiltZ = Mathf.Clamp(-mouseX * _rotationAmount, -_maxRotationAmount, _maxRotationAmount);
			Vector3 moveRotation = new Vector3(Mathf.Max(-moveY * 0.4f, 0) * _rotationMovementMultiplier, 0, -moveX * _rotationMovementMultiplier);
			Quaternion targetRotation = Quaternion.Euler(tiltX, 0, tiltZ) * Quaternion.Euler(moveRotation);

			_finalPosition = Vector3.Lerp(_finalPosition, targetPosition, deltaTime * _smooth);
			_finalRotation = Quaternion.Slerp(_finalRotation, targetRotation, deltaTime * _rotationSmooth);

			return new Pose { Position = _finalPosition, Rotation = _finalRotation };
		}
	}
}
