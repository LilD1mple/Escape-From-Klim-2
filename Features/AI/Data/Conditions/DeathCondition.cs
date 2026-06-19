using EFK2.Features.AI.Data.Context;
using EFK2.Features.Player.Healthing;

namespace EFK2.Features.AI.Data.Conditions
{
	public sealed class DeathCondition : AICondition
	{
		private readonly Health _health;

		public DeathCondition(AIContext context)
		{
			_health = context.Get<Health>(AIContextKeys.HealthKey);
		}

		public override bool IsMet()
		{
			return _health.IsDead;
		}
	}
}
