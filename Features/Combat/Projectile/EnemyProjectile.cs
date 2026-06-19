using EFK2.Core.Extensions;
using EFK2.Core.Initialization.Interfaces;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.Player.Container.Interfaces;
using EFK2.Features.Player.Healthing;
using EFK2.Features.Player.Healthing.Provider.Interfaces;
using EFK2.Features.Player.Target.Interfaces;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace EFK2.Features.Combat.Projectiles
{
	public class EnemyProjectile : Projectile, IInitializable<float>
	{
		[Header("Explosion")]
		[SerializeField] private float _explosionRadius;

		[Header("Projectile Movement")]
		[SerializeField] private Vector3 _targetOffset;
		[SerializeField] private float _sideMovementAngle;
		[SerializeField] private float _upMovementAngle;

		private float _randomSideAngle;
		private float _randomUpAngle;
		private float _explosionRadiusSqr;

		private Vector3 _targetPosition;
		private Vector3 _projectileVelocity;
		private Vector3 _projectileAngularVelocity;

		private Health _playerHealth;
		private PauseService _pauseService;

		private ITargetProvider _targetService;
		private IPlayerDamageProvider _playerDamageProvider;

		[Inject]
		public void Construct(ITargetProvider targetService, IPlayerContainer playerContainer, IPlayerDamageProvider playerDamageProvider, PauseService pauseService)
		{
			_playerHealth = playerContainer.Health;
			_targetService = targetService;
			_playerDamageProvider = playerDamageProvider;
			_pauseService = pauseService;
		}

		public void Initialize(float args)
		{
			SetDamage(args);
		}

		protected override void OnProjectileAwake()
		{
			_pauseService.Register(this);

			_explosionRadiusSqr = _explosionRadius * _explosionRadius;

			_randomUpAngle = Random.Range(0, _upMovementAngle);

			_randomSideAngle = Random.Range(-_sideMovementAngle, _sideMovementAngle);
		}

		protected override void OnProjectileSpawn()
		{
			UpdateTargetPosition();
		}

		protected override void OnProjectileDestroyed()
		{
			_pauseService.Unregister(this);
		}

		protected override void OnProjectileRun()
		{
			CalculateMovement();
		}

		protected override void OnProjectileDispose()
		{
			PerformAttack();
		}

		protected override void OnPause(bool isPaused)
		{
			if (gameObject.activeSelf)
			{
				isPaused.CompareByTernaryOperation(PauseProjectile, UnpauseProjectile);
			}
		}

		private void CalculateMovement()
		{
			Vector3 forward = _targetPosition + _targetOffset - transform.position;
			Vector3 crossDirection = Vector3.Cross(forward, Vector3.up);

			Quaternion randomDeltaRotation = Quaternion.Euler(0, _randomSideAngle, 0) * Quaternion.AngleAxis(_randomUpAngle, crossDirection);
			Vector3 direction = randomDeltaRotation * (_targetPosition + _targetOffset - transform.position);

			float distanceThisFrame = Time.deltaTime * MovementSpeed;

			transform.position = Vector3.MoveTowards(transform.position, transform.position + direction, distanceThisFrame);
			transform.rotation = Quaternion.LookRotation(direction);
		}

		private void UpdateTargetPosition()
		{
			_targetService.TryGetTargetPosition(out _targetPosition);
		}

		private void PerformAttack()
		{
			if (transform.IsWithinSqrDistance(_playerHealth.transform, _explosionRadiusSqr))
			{
				_playerDamageProvider.TakeDamage(Damage);
			}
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
}