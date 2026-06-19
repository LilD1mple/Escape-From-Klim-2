using EFK2.Features.AI.Data.Context;
using EFK2.Features.Player.Healthing;

namespace EFK2.Features.AI.Data.Behaviours
{
	public sealed class InvincibleBehaviour : AIBehaviour
	{
		private readonly Health _health;

		public InvincibleBehaviour(AIContext context)
		{
			_health = context.Get<Health>(AIContextKeys.HealthKey);
		}

		public override void OnEnter()
		{
			_health.Invincible = true;
		}

		public override void OnExit()
		{
			_health.Invincible = false;
		}
	}
}
