using EFK2.Features.AI.Data.Behaviours;
using EFK2.Features.AI.Data.Context;
using Zenject;

namespace EFK2.Features.AI.Data.Factories
{
	public sealed class MovementBehaviourFactory
	{
		private readonly AIContext _context;

		[Inject]
		public MovementBehaviourFactory(AIContext context)
		{
			_context = context;
		}

		public ChaseToTargetBehaviour CreateChase(float speed)
		{
			return new ChaseToTargetBehaviour(_context, speed);
		}

		public RotateTowardsTargetBehaviour CreateRotation()
		{
			return new RotateTowardsTargetBehaviour(_context);
		}

		public EnablePathAgentBehaviour CreatePathAgentEnabler()
		{
			return new EnablePathAgentBehaviour(_context);
		}
	}
}
