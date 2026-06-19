using EFK2.Features.AI.Data.Behaviours;
using EFK2.Features.AI.Data.Context;
using EFK2.Features.AI.Data.Enums;
using Zenject;

namespace EFK2.Features.AI.Data.Factories
{
	public sealed class AnimationBehaviourFactory
	{
		private readonly AIContext _context;

		[Inject]
		public AnimationBehaviourFactory(AIContext context)
		{
			_context = context;
		}

		public PlayAnimationBehaviour CreateTrigger(string triggerName)
		{
			return new PlayAnimationBehaviour(_context, AnimatorActionType.SetTrigger, AnimatorExitActionType.None, triggerName);
		}

		public PlayAnimationBehaviour CreateExitTrigger(string triggerName)
		{
			return new PlayAnimationBehaviour(_context, AnimatorActionType.None, AnimatorExitActionType.SetTrigger, triggerName);
		}

		public PlayAnimationBehaviour CreateBool(string boolName, bool enterState, bool exitState)
		{
			return new PlayAnimationBehaviour(_context, AnimatorActionType.SetBool, AnimatorExitActionType.SetBool, boolName, enterState, exitState);
		}

		public PlayAnimationBehaviour CreateAnimation(string animationName)
		{
			return new PlayAnimationBehaviour(_context, AnimatorActionType.Play, AnimatorExitActionType.SetBool, animationName);
		}
	}
}
