using EFK2.Features.Player.Inventory.ItemMovement.Calculators.Interfaces;
using EFK2.Features.Player.Inventory.ItemMovement.Interfaces;
using UnityEngine;

namespace EFK2.Features.Player.Inventory.ItemMovement.Calculators
{
	public sealed class HeadBobCalculator : IHandAnimationEffect
	{
		private float _currentAmount;

		private Vector3 _finalPosition;
		private Vector3 _finalRotation;
		private Vector3 _startPosition = Vector3.zero;
		private Vector3 _startRotation = Vector3.zero;

		private readonly float _amount;
		private readonly float _sprintAmount;
		private readonly float _frequency;
		private readonly float _smooth;
		private readonly float _toggleSpeed;
		private readonly float _rotationMultiplier;

		public HeadBobCalculator(float amount, float sprintAmount, float frequency, float smooth, float toggleSpeed, float rotationMultiplier)
		{
			_amount = amount;
			_sprintAmount = sprintAmount;
			_frequency = frequency;
			_smooth = smooth;
			_toggleSpeed = toggleSpeed;
			_rotationMultiplier = rotationMultiplier;
			_currentAmount = _amount;
		}

		public Pose Calculate(IHandAnimationDataProvider data, float deltaTime)
		{
			float speed = new Vector3(data.Velocity.x, 0, data.Velocity.z).magnitude;

			_currentAmount = Mathf.Lerp(_currentAmount, data.IsRunning ? _amount * _sprintAmount : _amount, deltaTime * _toggleSpeed);

			Vector3 targetPosition = _startPosition;
			Vector3 targetRotation = _startRotation;

			if (speed > _toggleSpeed && data.IsGrounded)
			{
				Vector3 headBobMotion = Vector3.zero;
				headBobMotion.y += Mathf.Sin(Time.time * _frequency) * _currentAmount * 2f;
				headBobMotion.x += Mathf.Cos(Time.time * _frequency / 2f) * _currentAmount * 1.3f;
				targetPosition += headBobMotion;

				targetRotation += new Vector3(-headBobMotion.z, 0, headBobMotion.x) * _rotationMultiplier * 10;
			}

			_finalPosition = Vector3.Lerp(_finalPosition, targetPosition, _smooth * deltaTime);
			_finalRotation = Vector3.Lerp(_finalRotation, targetRotation, _smooth * deltaTime);

			return new Pose { Position = _finalPosition, Rotation = Quaternion.Euler(_finalRotation) };
		}
	}
}
