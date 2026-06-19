using EFK2.Features.Combat.Overlap;
using EFK2.Features.GameFlow.Pause.Interfaces;
using EFK2.Features.Player.Shake;
using EFK2.Features.Player.Shake.Intefaces;
using EFK2.Features.Spawning.Handlers;
using EFK2.Features.Spawning.Handlers.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using NaughtyAttributes;
using System;
using UnityEngine;
using Zenject;
using IPoolable = EFK2.Features.Spawning.Pooling.Interfaces.IPoolable;

namespace EFK2.Features.Combat.Spells
{
	[SelectionBase]
	public abstract class Spell : MonoBehaviour, IPauseable, IPoolable
	{
		[Header("Main")]
		[SerializeField] private OverlapSettings _overlapSettings;

		[Header("Source")]
		[SerializeField] private ParticleSystem _selfParticleVXF;

		[Header("Attack Options")]
		[SerializeField] private bool _startAttackOnSpawn = true;
		[SerializeField, Min(0f)] private float _attackDelay;
		[SerializeField, Min(0f)] private float _damageAmount;

		[Header("Auto Dispose")]
		[SerializeField] private bool _enableAutoDispose = true;
		[SerializeField, ShowIf(nameof(_enableAutoDispose)), Min(0.01f)] private float _autoDisposeTime;

		[Header("Camera Shake")]
		[SerializeField] private bool _enableShake = true;
		[SerializeField] private ShakeIntensity _shakeIntensity;

		private bool _isPaused;
		private bool _isDisposed;

		private IDespawnHandler _despawnHandler;

		private ICameraShakeService _cameraShakeService;

		protected IDespawnHandler DespawnHandler => _despawnHandler;

		protected OverlapSettings OverlapSettings => _overlapSettings;

		public ParticleSystem SelfParticleVXF => _selfParticleVXF;

		protected bool IsPaused => _isPaused;
		protected bool IsDisposed => _isDisposed;

		protected float Damage => _damageAmount;
		protected float AttackDelay => _attackDelay;

#if UNITY_EDITOR
		private void OnDrawGizmos()
		{
			_overlapSettings.TryDrawGizmos();
		}
#endif

		private void OnParticleCollision(GameObject other)
		{
			OnParticleCollided(other);
		}

		[Inject]
		public void Construct(IPoolObjectDespawner poolObjectDespawner, ICameraShakeService cameraShakeService)
		{
			_cameraShakeService = cameraShakeService;
			_despawnHandler = new DespawnHandler<Spell>(poolObjectDespawner, this, _autoDisposeTime);
		}

		public void OnSpawn()
		{
			_isDisposed = false;

			OnSpellSpawn();

			if (_startAttackOnSpawn)
			{
				StartAttack();
			}

			if (_enableAutoDispose)
			{
				_despawnHandler.Despawn();
			}
		}

		public void OnDespawn()
		{
			_isDisposed = true;

			OnSpellDisposed();
		}

		public void SetPause(bool isPaused)
		{
			_isPaused = isPaused;

			OnPause(isPaused);
		}

		public void SetDamage(float damage)
		{
			if (damage < 0f)
				throw new ArgumentOutOfRangeException(nameof(damage));

			_damageAmount = damage;
		}

		public void ShakeCamera()
		{
			if (_enableShake == false)
				return;

			_cameraShakeService.Shake(_shakeIntensity);
		}

		public virtual void StartAttack() { }
		protected virtual void OnPause(bool isPaused) { }
		protected virtual void OnSpellSpawn() { }
		protected virtual void OnSpellDisposed() { }
		protected virtual void OnPerformAttack() { }
		protected virtual void OnParticleCollided(GameObject other) { }
	}
}