namespace EFK2.Features.AI.Data.Behaviours.Waiting
{
	public abstract class WaitBehaviourBase : AIBehaviour
	{
		public bool IsFinished { get; protected set; } = false;

		public sealed override void OnEnter()
		{
			BeginWait();
		}

		public sealed override void OnUpdate()
		{
			if (IsWaitComplete() && IsFinished == false)
			{
				IsFinished = true;
			}
		}

		public sealed override void OnExit()
		{
			EndWait();

			IsFinished = false;
		}

		protected abstract void BeginWait();
		protected abstract bool IsWaitComplete();
		protected virtual void EndWait() { }
	}
}
