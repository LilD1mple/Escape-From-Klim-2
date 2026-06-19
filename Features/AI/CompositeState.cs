using EFK2.Features.AI.ContextStateMachine;
using EFK2.Features.AI.Data.Behaviours;
using System.Collections.Generic;

namespace EFK2.Features.AI.States
{
	public sealed class CompositeState : State
	{
		private readonly List<AIBehaviour> _behaviours;

		public CompositeState(string name, List<AIBehaviour> behaviours, string animatorStateName) : base(name, animatorStateName)
		{
			_behaviours = behaviours;
		}

		public List<AIBehaviour> Behaviours => _behaviours;

		public override void OnEnter()
		{
			for (int i = 0; i < _behaviours.Count; i++)
			{
				_behaviours[i].OnEnter();
			}
		}

		public override void OnRun()
		{
			for (int i = 0; i < _behaviours.Count; i++)
			{
				_behaviours[i].OnUpdate();
			}
		}

		public override void OnFixedRun()
		{
			for (int i = 0; i < _behaviours.Count; i++)
			{
				_behaviours[i].OnFixedUpdate();
			}
		}

		public override void OnExit()
		{
			for (int i = 0; i < _behaviours.Count; i++)
			{
				_behaviours[i].OnExit();
			}
		}
	}
}
