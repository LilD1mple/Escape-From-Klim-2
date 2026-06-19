using EFK2.Features.AI.Data.Context;
using UnityEngine.Events;

namespace EFK2.Features.AI.Data.Behaviours
{
	public sealed class ActionCallBehaviour : AIBehaviour
	{
		private readonly string _enterCallbackName;
		private readonly string _exitCallbackName;

		private readonly AIContext _context;

		public ActionCallBehaviour(AIContext context, string enterCallbackName, string exitCallbackName)
		{
			_context = context;
			_enterCallbackName = enterCallbackName;
			_exitCallbackName = exitCallbackName;
		}

		public override void OnEnter()
		{
			CallActionByName(_enterCallbackName);
		}

		public override void OnExit()
		{
			CallActionByName(_exitCallbackName);
		}

		private void CallActionByName(string name)
		{
			if (string.IsNullOrEmpty(name))
				return;

			UnityEvent action = _context.Get<UnityEvent>(name);

			action?.Invoke();
		}
	}
}
