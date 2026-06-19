using EFK2.Core.Extensions;
using EFK2.Features.AI.Data.Context;
using UnityEngine;

namespace EFK2.Features.AI.Data.Conditions
{
	public sealed class RaycastCondition : AICondition
	{
		private readonly float _distance;

		private readonly Transform _agent;
		private readonly Transform _target;

		private readonly LayerMask _layerMask;

		public RaycastCondition(AIContext context, LayerMask layerMask, float distance)
		{
			_agent = context.Get<Transform>(AIContextKeys.AgentTransformKey);
			_target = context.Get<Transform>(AIContextKeys.TargetTransformKey);

			_distance = distance;
			_layerMask = layerMask;
		}

		public override bool IsMet()
		{
			return _agent.RaycastTarget(_target, _distance, _layerMask) == false;
		}
	}
}
