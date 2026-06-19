using EFK2.Features.AI.Combat.Interfaces;
using EFK2.Features.Spawning;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.AI.Data.Behaviours
{
	public sealed class ChangeProjectileBehaviour : AIBehaviour
	{
		private readonly float _projectileDamage;

		private readonly AssetReferenceGameObject _projectileReference;

		private readonly IAttackExecutor _attackExecutor;

		public ChangeProjectileBehaviour(IAttackExecutor attackExecutor, AssetReferenceGameObject projectileReference, float damage)
		{
			_projectileReference = projectileReference;
			_projectileDamage = damage;
			_attackExecutor = attackExecutor;
		}

		public override void OnEnter()
		{
			if (_attackExecutor is IConfigurableAttackExecutor<EnemyProjectileAttackData> configurableAttackExecutor)
			{
				configurableAttackExecutor.Configure(new EnemyProjectileAttackData(_projectileReference, _projectileDamage));
			}
		}
	}
}
