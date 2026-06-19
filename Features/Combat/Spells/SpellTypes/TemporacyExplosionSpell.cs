using Cysharp.Threading.Tasks;
using EFK2.Core.Extensions;
using EFK2.Features.Player.Healthing.Interfaces;
using System;
using System.Collections.Generic;

namespace EFK2.Features.Combat.Spells
{
	public class TemporacyExplosionSpell : Spell
	{
		private readonly List<IDamagable> _overlapResults = new(32);

		public override void StartAttack()
		{
			WaitForDelay().Forget();
		}

		private async UniTaskVoid WaitForDelay()
		{
			if (AttackDelay > 0)
			{
				await UniTask.Delay(TimeSpan.FromSeconds(AttackDelay));
			}

			OnPerformAttack();

			ShakeCamera();
		}

		protected override void OnPerformAttack()
		{
			if (OverlapSettings.TryFind(_overlapResults))
				_overlapResults.ForEach(ApplyDamage);
		}

		private void ApplyDamage(IDamagable damageable)
		{
			damageable.TakeDamage(Damage);
		}
	}
}