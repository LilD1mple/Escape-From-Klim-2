using EFK2.Features.AI.ContextStateMachine;
using EFK2.Features.AI.Data.Definitions;
using System.Collections.Generic;

namespace EFK2.Features.AI.Data.Builder.Interfaces
{
	public interface IAIStateMachineBuilder
	{
		void Build(StateMachine machine, List<AIStateDefinition> states, List<AITransitionDefinition> transitions,
			 List<AITransitionDefinition> anyTransitions);
	}
}
