namespace EFK2.Features.AI.Data.Behaviours
{
	public abstract class AIBehaviour
	{
		public virtual void OnEnter() { }
		public virtual void OnUpdate() { }
		public virtual void OnFixedUpdate() { }
		public virtual void OnExit() { }
	}
}
