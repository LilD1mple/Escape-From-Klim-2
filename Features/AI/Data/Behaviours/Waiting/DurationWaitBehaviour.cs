using UnityEngine;

namespace EFK2.Features.AI.Data.Behaviours.Waiting
{
	public sealed class DurationWaitBehaviour : WaitBehaviourBase
	{
		private float _endTime;

		private readonly float _duration;

		public DurationWaitBehaviour(float duration)
		{
			_duration = duration;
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
