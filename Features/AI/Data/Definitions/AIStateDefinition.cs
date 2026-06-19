using EFK2.Features.AI.ContextStateMachine;
using EFK2.Features.AI.Data.Behaviours;
using EFK2.Features.AI.States;
using System.Collections.Generic;

namespace EFK2.Features.AI.Data.Definitions
{
	public sealed class AIStateDefinition
	{
		public AIStateDefinition(string name, List<AIBehaviour> behaviours, string animatorStateName = null)
		{
			AnimatorStateName = animatorStateName ?? name;
			State = new CompositeState(name, behaviours, AnimatorStateName);
		}

		public string Name => State.Name;
		public string AnimatorStateName { get; }
		public State State { get; }
	}
}
