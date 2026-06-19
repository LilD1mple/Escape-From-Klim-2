using EFK2.Features.AI.Combat.Interfaces;
using EFK2.Features.Player.Healthing.Provider.Interfaces;
using System;
using UnityEngine;
using Zenject;

namespace EFK2.Features.AI.Combat
{
	public class MeleeAttackExecutor : MonoBehaviour, IConfigurableAttackExecutor<float>
	{
		private float _damage;

		private IPlayerDamageProvider _playerDamageProvider;

		[Inject]
		public void Construct(IPlayerDamageProvider playerDamageProvider)
		{
			_playerDamageProvider = playerDamageProvider;
		}

		public void Configure(float data)
		{
			if (data < 0f)
				throw new ArgumentOutOfRangeException(nameof(data));

			_damage = data;
		}

		public void ExecuteAttack()
		{
			_playerDamageProvider.TakeDamage(_damage);
		}
	}
}
