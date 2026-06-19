using EFK2.Features.AI.Data.Context;
using Pathfinding;
using UnityEngine;

namespace EFK2.Features.AI.Data.Behaviours
{
	public sealed class ChaseToTargetBehaviour : AIBehaviour
	{
		private readonly Transform _target;
		private readonly AIPath _aIPath;

		public ChaseToTargetBehaviour(AIContext context, float runSpeed)
		{
			_target = context.Get<Transform>(AIContextKeys.TargetTransformKey);
			_aIPath = context.Get<AIPath>(AIContextKeys.AIPathKey);
			_aIPath.maxSpeed = runSpeed;
		}

		public override void OnFixedUpdate()
		{
			_aIPath.destination = _target.position;
		}
	}
}
