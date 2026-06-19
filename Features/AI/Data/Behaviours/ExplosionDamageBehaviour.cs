using EFK2.Features.AI.Combat.Interfaces;

namespace EFK2.Features.AI.Data.Behaviours
{
	public sealed class ExplosionDamageBehaviour : AIBehaviour
	{
		private readonly IAttackExecutor _attackExecutor;

		public ExplosionDamageBehaviour(IAttackExecutor attackExecutor)
		{
			_attackExecutor = attackExecutor;
		}

		public override void OnEnter()
		{
			_attackExecutor.ExecuteAttack();
		}
	}
}
