using EFK2.Core.Extensions;
using EFK2.Core.Initialization.Interfaces;
using EFK2.Features.Combat.Overlap;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.Player.Healthing.Interfaces;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Combat.Projectiles
{
	public class ExplosiveProjectile : Projectile, IInitializable<MovementArgs>
	{
		[Header("Explosion")]
		[SerializeField] private OverlapSettings _overlapSettings;

		private PauseService _pauseService;

		private readonly List<IDamagable> _explosionOverlapResults = new(32);

		private Vector3 _projectileVelocity;
		private Vector3 _projectileAngularVelocity;

#if UNITY_EDITOR
		private void OnDrawGizmos()
		{
			_overlapSettings.TryDrawGizmos();
		}
#endif
		[Inject]
		public void Construct(PauseService pauseService)
		{
			_pauseService = pauseService;
		}

		public void Initialize(MovementArgs args)
		{
			Rigidbody.AddForce(args.MoveDirection * MovementSpeed, args.ForceMode);
		}

		protected override void OnProjectileDispose()
		{
			PerformAttack();
		}

		protected override void OnProjectileAwake()
		{
			_pauseService.Register(this);
		}

		protected override void OnProjectileDestroyed()
		{
			_pauseService.Unregister(this);
		}

		protected override void OnPause(bool isPaused)
		{
			if (gameObject.activeSelf)
				isPaused.CompareByTernaryOperation(PauseProjectile, UnpauseProjectile);
		}

		private void PerformAttack()
		{
			if (_overlapSettings.TryFind(_explosionOverlapResults))
				_explosionOverlapResults.ForEach(ApplyDamage);
		}

		private void ApplyDamage(IDamagable damageable)
		{
			damageable.TakeDamage(Damage);
		}

		private void PauseProjectile()
		{
			_projectileVelocity = Rigidbody.velocity;

			_projectileAngularVelocity = Rigidbody.angularVelocity;

			Rigidbody.velocity = Vector3.zero;

			Rigidbody.angularVelocity = Vector3.zero;
		}

		private void UnpauseProjectile()
		{
			Rigidbody.velocity = _projectileVelocity;

			Rigidbody.angularVelocity = _projectileAngularVelocity;
		}
	}

	public readonly struct MovementArgs
	{
		public MovementArgs(Vector3 moveDirection, ForceMode forceMode)
		{
			MoveDirection = moveDirection;
			ForceMode = forceMode;
		}

		public Vector3 MoveDirection { get; }
		public ForceMode ForceMode { get; }
	}
}