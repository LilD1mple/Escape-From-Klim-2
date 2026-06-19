namespace EFK2.Features.AI.ContextStateMachine
{
	public abstract class State
	{
		protected State(string name, string animatorStateName)
		{
			Name = name;
			AnimatorStateName = animatorStateName;
		}

		public bool IsActive { get; set; }
		public string Name { get; }
		public string AnimatorStateName { get; }

		public virtual void OnEnter() { }
		public virtual void OnExit() { }
		public virtual void OnRun() { }
		public virtual void OnFixedRun() { }
	}
}