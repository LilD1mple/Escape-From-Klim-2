using EFK2.Features.AI.Data.Context;
using EFK2.Features.AI.Data.Enums;
using UnityEngine;

namespace EFK2.Features.AI.Data.Behaviours
{
	public sealed class PlayAnimationBehaviour : AIBehaviour
	{
		private readonly bool _enterBoolValue;
		private readonly bool _exitBoolValue;

		private readonly int _animationHash;

		private readonly float _floatValue;

		private readonly Animator _animator;

		private readonly AnimatorActionType _enterAction;
		private readonly AnimatorExitActionType _exitAction;

		public PlayAnimationBehaviour(AIContext context, AnimatorActionType enterAction, AnimatorExitActionType exitAction, string animationName, bool enterBoolValue = true, bool exitBoolValue = false, float floatValue = 0f)
		{
			_floatValue = floatValue;
			_enterAction = enterAction;
			_exitAction = exitAction;
			_enterBoolValue = enterBoolValue;
			_exitBoolValue = exitBoolValue;
			_animator = context.Get<Animator>(AIContextKeys.AnimatorKey);
			_animationHash = Animator.StringToHash(animationName);
		}

		public override void OnEnter()
		{
			switch (_enterAction)
			{
				case AnimatorActionType.Play:
					_animator.Play(_animationHash);
					break;
				case AnimatorActionType.SetTrigger:
					_animator.SetTrigger(_animationHash);
					break;
				case AnimatorActionType.SetBool:
					_animator.SetBool(_animationHash, _enterBoolValue);
					break;
			}
		}

		public override void OnExit()
		{
			switch (_exitAction)
			{
				case AnimatorExitActionType.SetBool:
					_animator.SetBool(_animationHash, _exitBoolValue);
					break;
				case AnimatorExitActionType.SetTrigger:
					_animator.SetTrigger(_animationHash);
					break;
			}
		}
	}
}
