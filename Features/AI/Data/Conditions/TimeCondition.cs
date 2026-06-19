using EFK2.Features.AI.Data.Behaviours.Waiting;

namespace EFK2.Features.AI.Data.Conditions
{
	public sealed class TimeCondition : AICondition
	{
		private readonly WaitBehaviourBase _waitBehaviourBase;

		public TimeCondition(WaitBehaviourBase waitBehaviourBase)
		{
			_waitBehaviourBase = waitBehaviourBase;
		}

		public override bool IsMet()
		{
			return _waitBehaviourBase.IsFinished;
		}
	}
}
