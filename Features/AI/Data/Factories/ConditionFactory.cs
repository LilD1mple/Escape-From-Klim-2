using EFK2.Core.Extensions;
using EFK2.Features.AI.Data.Behaviours.Waiting;
using EFK2.Features.AI.Data.Conditions;
using EFK2.Features.AI.Data.Context;
using UnityEngine;
using Zenject;

namespace EFK2.Features.AI.Data.Factories
{
	public sealed class ConditionFactory
	{
		private readonly AIContext _context;

		[Inject]
		public ConditionFactory(AIContext context)
		{
			_context = context;
		}

		public DistanceCondition CreateDistanceCondition(Comparison comparison, float distance)
		{
			return new DistanceCondition(_context, comparison, distance);
		}

		public RaycastCondition CreateRaycastCondition(LayerMask layerMask, float distance)
		{
			return new RaycastCondition(_context, layerMask, distance);
		}

		public TimeCondition CreateTimeCondition(WaitBehaviourBase waitBehaviourBase)
		{
			return new TimeCondition(waitBehaviourBase);
		}

		public AttackCondition CreateAttackCondition()
		{
			return new AttackCondition(_context);
		}

		public DeathCondition CreateDeathCondition()
		{
			return new DeathCondition(_context);
		}
	}
}
