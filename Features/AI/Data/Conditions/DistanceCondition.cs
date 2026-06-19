using EFK2.Core.Extensions;
using EFK2.Features.AI.Data.Context;
using UnityEngine;

namespace EFK2.Features.AI.Data.Conditions
{
	public sealed class DistanceCondition : AICondition
	{
		private readonly float _distance;

		private readonly Comparison _comparison;

		private readonly Transform _agent;
		private readonly Transform _target;

		public DistanceCondition(AIContext context, Comparison comparison, float distance)
		{
			_agent = context.Get<Transform>(AIContextKeys.AgentTransformKey);
			_target = context.Get<Transform>(AIContextKeys.TargetTransformKey);

			_distance = distance;
			_comparison = comparison;
		}

		public override bool IsMet()
		{
			return _target.IsWithinDistance(_agent, _distance, _comparison);
		}
	}
}
