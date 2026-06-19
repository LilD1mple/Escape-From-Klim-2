using System;

namespace EFK2.Features.AI.ContextStateMachine
{
	public sealed class Transition
	{
		public Transition(State from, State to, Func<bool> condition)
		{
			From = from;
			To = to;
			Condition = condition;
		}

		public Func<bool> Condition { get; }
		public State To { get; }
		public State From { get; }
	}
}