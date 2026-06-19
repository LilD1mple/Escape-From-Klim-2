using System;

namespace EFK2.Features.AI.Data.Definitions
{
	public sealed class AITransitionDefinition
	{
		public AITransitionDefinition(string from, string to, Func<bool> condition)
		{
			FromState = from;
			ToState = to;
			Condition = condition;
		}

		public string FromState { get; }
		public string ToState { get; }
		public Func<bool> Condition { get; }
	}
}
