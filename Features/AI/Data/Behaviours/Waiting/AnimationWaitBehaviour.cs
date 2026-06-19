using System.Linq;
using UnityEngine;

namespace EFK2.Features.AI.Data.Behaviours.Waiting
{
	public sealed class AnimationWaitBehaviour : WaitBehaviourBase
	{
		private float _endTime;

		private readonly float _duration;

		public AnimationWaitBehaviour(Animator animator, string animationName)
		{
			_duration = animator.runtimeAnimatorController.animationClips.FirstOrDefault(a => a.name == animationName).length;
		}

		protected override void BeginWait()
		{
			_endTime = Time.time + _duration;
		}

		protected override bool IsWaitComplete()
		{
			return Time.time >= _endTime;
		}
	}
}
