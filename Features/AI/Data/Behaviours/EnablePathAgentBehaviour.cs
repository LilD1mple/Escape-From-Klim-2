using EFK2.Features.AI.Data.Context;
using Pathfinding;

namespace EFK2.Features.AI.Data.Behaviours
{
	public sealed class EnablePathAgentBehaviour : AIBehaviour
	{
		private readonly AIPath _aIPath;

		public EnablePathAgentBehaviour(AIContext context)
		{
			_aIPath = context.Get<AIPath>(AIContextKeys.AIPathKey);
		}

		public override void OnEnter()
		{
			_aIPath.enabled = true;
		}

		public override void OnExit()
		{
			_aIPath.enabled = false;
		}
	}
}
