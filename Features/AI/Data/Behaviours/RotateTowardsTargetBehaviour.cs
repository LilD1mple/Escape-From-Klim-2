using EFK2.Features.AI.Data.Context;
using UnityEngine;

namespace EFK2.Features.AI.Data.Behaviours
{
	public sealed class RotateTowardsTargetBehaviour : AIBehaviour
	{
		private readonly float _rotationSpeed;

		private readonly Transform _agent;
		private readonly Transform _target;

		public RotateTowardsTargetBehaviour(AIContext context, float rotationSpeed = 10f)
		{
			_rotationSpeed = rotationSpeed;
			_agent = context.Get<Transform>(AIContextKeys.AgentTransformKey);
			_target = context.Get<Transform>(AIContextKeys.TargetTransformKey);
		}

		public override void OnUpdate()
		{
			Vector3 direction = _target.position - _agent.position;
			direction.y = 0;

			if (direction == Vector3.zero)
				return;

			Quaternion targetRotation = Quaternion.LookRotation(direction);

			_agent.rotation = Quaternion.Slerp(_agent.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
		}
	}
}
