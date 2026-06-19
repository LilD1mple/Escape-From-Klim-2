using EFK2.Core.Extensions;
using EFK2.Features.AI.Data.Context;
using UnityEngine;

namespace EFK2.Features.AI.Data.Conditions
{
	public sealed class AttackCondition : AICondition
	{
		private readonly Transform _agent;
		private readonly Transform _target;

		public AttackCondition(AIContext context)
		{
			_agent = context.Get<Transform>(AIContextKeys.AgentTransformKey);
			_target = context.Get<Transform>(AIContextKeys.TargetTransformKey);
		}

		public override bool IsMet()
		{
			return _agent.IsAttackPossible(_target);
		}
	}
}
