using System;

namespace EFK2.Features.AI.Data.Behaviours
{
	public sealed class EventBehaviour : AIBehaviour
	{
		private readonly Action _callback;

		public EventBehaviour(Action callback)
		{
			_callback = callback;
		}

		public override void OnEnter()
		{
			_callback?.Invoke();
		}
	}
}
