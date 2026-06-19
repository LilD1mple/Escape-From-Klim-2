using Cysharp.Threading.Tasks;
using EFK2.Features.Combat.Projectiles;
using EFK2.Features.Combat.Projectiles.Factory.Interfaces;
using EFK2.Features.Player.Buff.Stats.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Combat.Weapons
{
	public sealed class CrossWeapon : IWeapon
	{
		private bool _isAttacking = false;

		private IStat<float> _fireRateStat;

		private readonly AssetReferenceGameObject _projectilePrefab;
		private readonly Transform _spawnPoint;

		private readonly CrossAnimator _animator;

		private readonly IProjectileSpawner _spawner;
		private readonly IStatSystem _statSystem;

		private const string FireRateId = "weapon.fire_rate";

		public CrossWeapon(IProjectileSpawner spawner, IStatSystem statSystem, CrossAnimator animator, AssetReferenceGameObject projectilePrefabReference, Transform spawnPoint)
		{
			_animator = animator;
			_spawner = spawner;
			_statSystem = statSystem;
			_projectilePrefab = projectilePrefabReference;
			_spawnPoint = spawnPoint;
		}

		private IStat<float> FireRateStat => _fireRateStat ??= _statSystem.GetStat<float>(FireRateId);

		public void Attack()
		{
			TryAttackAsync().Forget();
		}

		private async UniTask TryAttackAsync()
		{
			if (_isAttacking)
				return;

			try
			{
				_isAttacking = true;

				float baseFireRate = FireRateStat.BaseValue;
				float currentFireRate = FireRateStat.Value;
				float speedMultiplier = (baseFireRate > 0.01f) ? (currentFireRate / baseFireRate) : 1f;

				UniTask animationTask = _animator.PlayAttackAnimationAsync(speedMultiplier);

				await _spawner.SpawnAsync(_projectilePrefab, new MovementArgs(_spawnPoint.forward, ForceMode.Impulse), _spawnPoint.position, _spawnPoint.rotation);

				await animationTask;
			}
			finally
			{
				_isAttacking = false;
			}
		}
	}
}
