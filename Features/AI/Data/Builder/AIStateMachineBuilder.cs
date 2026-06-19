using EFK2.Features.AI.ContextStateMachine;
using EFK2.Features.AI.Data.Builder.Interfaces;
using EFK2.Features.AI.Data.Definitions;
using System.Collections.Generic;
using System.Linq;

namespace EFK2.Features.AI.Data.Builder
{
	public sealed class AIStateMachineBuilder : IAIStateMachineBuilder
	{
		public void Build(StateMachine machine, List<AIStateDefinition> states, List<AITransitionDefinition> transitions, List<AITransitionDefinition> anyTransitions)
		{
			Dictionary<string, State> stateMap = states.ToDictionary(s => s.Name, s => s.State);

			BuildTransitions(machine, transitions, stateMap);

			BuildAnyTransitions(machine, anyTransitions, stateMap);
		}

		private void BuildTransitions(StateMachine machine, List<AITransitionDefinition> transitions, Dictionary<string, State> stateMap)
		{
			for (int i = 0; i < transitions.Count; i++)
			{
				AITransitionDefinition transition = transitions[i];

				if (stateMap.TryGetValue(transition.FromState, out var from) &&
					stateMap.TryGetValue(transition.ToState, out var to))
				{
					machine.AddTransition(from, to, transition.Condition);
				}
			}
		}

		private void BuildAnyTransitions(StateMachine machine, List<AITransitionDefinition> anyTransitions, Dictionary<string, State> stateMap)
		{
			for (int i = 0; i < anyTransitions.Count; i++)
			{
				AITransitionDefinition anyTransition = anyTransitions[i];

				if (stateMap.TryGetValue(anyTransition.ToState, out var to))
				{
					machine.AddAnyTransition(to, anyTransition.Condition);
				}
			}
		}
	}
}
