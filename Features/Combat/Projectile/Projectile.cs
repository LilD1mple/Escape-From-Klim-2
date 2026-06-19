using Cysharp.Threading.Tasks;
using EFK2.Features.Combat.PostEffects;
using EFK2.Features.GameFlow.Pause.Interfaces;
using EFK2.Features.Player.Healthing.Interfaces;
using EFK2.Features.Spawning.Handlers;
using EFK2.Features.Spawning.Handlers.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;
using IPoolable = EFK2.Features.Spawning.Pooling.Interfaces.IPoolable;

namespace EFK2.Features.Combat.Projectiles
{
	[SelectionBase]
	[RequireComponent(typeof(Rigidbody))]
	public abstract class Projectile : MonoBehaviour, IPoolable, IPauseable
	{
		[Header("Common")]
		[SerializeField, Min(0.001f)] private float _damage = 10f;
		[SerializeField, Min(0.001f)] private float _movementSpeed = 10f;
		[SerializeField] private ProjectileDisposeType _disposeType = ProjectileDisposeType.OnAnyCollision;

		[Header("Rigidbody")]
		[SerializeField] private Rigidbody _projectileRigidbody;

		[Header("Projectile Lifetime")]
		[SerializeField, Min(1f)] private float _projectileLifetime = 5f;

		[Header("Effect On Destroy")]
		[SerializeField] private bool _spawnEffectOnDestroy = true;
		[SerializeField] private AssetReferenceGameObject _effectOnDestroyPrefabReference;
		[SerializeField, Min(0.1f)] private float _effectOnDestroyLifetime = 2f;

		private bool _isWaiting = false;

		private IDespawnHandler _selfDespawnHandler;
		private IDespawnHandler _projectilePostEffectDespawnHandler;

		private UniTaskCompletionSource<Collision> _collisionTaskCompletedSource;

		private CancellationTokenSource _linkedCancellationTokenSource;

		private IPoolObjectSpawner _poolObjectSpawner;
		private IPoolObjectDespawner _poolObjectDespawner;

		public bool IsProjectileDisposed { get; private set; }
		public bool IsPaused { get; private set; } = false;
		public float Damage => _damage;
		public float MovementSpeed => _movementSpeed;
		public ProjectileDisposeType DisposeType => _disposeType;
		protected Rigidbody Rigidbody => _projectileRigidbody;

		private void Awake()
		{
			_selfDespawnHandler = new DespawnHandler<Projectile>(_poolObjectDespawner, this);

			OnProjectileAwake();
		}

		private void Update()
		{
			if (IsPaused)
				return;

			OnProjectileRun();
		}

		private void OnCollisionEnter(Collision collision)
		{
			if (_isWaiting && _collisionTaskCompletedSource != null && !_collisionTaskCompletedSource.Task.Status.IsCompleted())
			{
				_collisionTaskCompletedSource.TrySetResult(collision);
			}
		}

		private void OnDestroy()
		{
			DisposeCancellationToken();

			_isWaiting = false;

			OnProjectileDestroyed();
		}

		[Inject]
		public void Construct(IPoolObjectSpawner poolObjectSpawner, IPoolObjectDespawner poolObjectDespawner)
		{
			_poolObjectSpawner = poolObjectSpawner;
			_poolObjectDespawner = poolObjectDespawner;
		}

		public void OnSpawn()
		{
			IsProjectileDisposed = false;

			StartWaitingForEvent();

			OnProjectileSpawn();
		}

		public void OnDespawn()
		{
			ResetProjectile();
		}

		public void SetPause(bool isPaused)
		{
			IsPaused = isPaused;

			OnPause(isPaused);
		}

		protected void SetDamage(float damage)
		{
			if (damage < 0)
				throw new ArgumentOutOfRangeException(nameof(damage));

			_damage = damage;
		}

		private async UniTaskVoid WaitForCollisionOrTimeoutAsync(CancellationToken token)
		{
			try
			{
				UniTask timerTask = UniTask.Delay(TimeSpan.FromSeconds(_projectileLifetime), cancellationToken: token);

				UniTask<Collision> collisionTask = _collisionTaskCompletedSource.Task;

				int winnerIndex = await UniTask.WhenAny(timerTask, collisionTask);

				if (winnerIndex == 0)
				{
					_collisionTaskCompletedSource?.TrySetCanceled(CancellationToken.None);

					BeginExplosion(null);
				}
				else
				{
					Collision collisionData = collisionTask.GetAwaiter().GetResult();

					BeginExplosion(collisionData);
				}
			}
			catch (OperationCanceledException)
			{
				_collisionTaskCompletedSource?.TrySetCanceled(token);
			}
			finally
			{
				_isWaiting = false;

				DisposeCancellationToken();
			}
		}

		private async UniTaskVoid InstantiateSpawnEffectAsync()
		{
			var effect = await _poolObjectSpawner.SpawnAsync<ProjectilePostEffect>(_effectOnDestroyPrefabReference, transform.position, Quaternion.identity);

			_projectilePostEffectDespawnHandler = new DespawnHandler<ProjectilePostEffect>(_poolObjectDespawner, effect, _effectOnDestroyLifetime);

			_projectilePostEffectDespawnHandler.Despawn();
		}

		private void BeginExplosion(Collision collision)
		{
			if (IsProjectileDisposed)
				return;

			if (collision == null)
			{
				DisposeProjectile();

				return;
			}

			if (collision.gameObject.TryGetComponent(out IDamagable damageable))
			{
				OnTargetCollision(collision, damageable);

				if (_disposeType == ProjectileDisposeType.OnTargetCollision)
				{
					DisposeProjectile();
				}
			}
			else
			{
				OnOtherCollision(collision);
			}

			OnAnyCollision(collision);

			if (_disposeType == ProjectileDisposeType.OnAnyCollision)
			{
				DisposeProjectile();
			}
		}

		private void StartWaitingForEvent()
		{
			CancelWaiting();

			_isWaiting = true;

			_linkedCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());

			_collisionTaskCompletedSource = new UniTaskCompletionSource<Collision>();

			WaitForCollisionOrTimeoutAsync(_linkedCancellationTokenSource.Token).Forget();
		}

		private void CancelWaiting()
		{
			if (_isWaiting)
			{
				DisposeCancellationToken();
			}
		}

		private void SpawnEffectOnDestroy()
		{
			if (_spawnEffectOnDestroy == false)
				return;

			InstantiateSpawnEffectAsync().Forget();
		}

		private void ResetRigidbody()
		{
			_projectileRigidbody.velocity = Vector3.zero;

			_projectileRigidbody.angularVelocity = Vector3.zero;
		}

		private void DisposeProjectile()
		{
			OnProjectileDispose();

			SpawnEffectOnDestroy();

			_selfDespawnHandler.Despawn();
		}

		private void ResetProjectile()
		{
			IsProjectileDisposed = true;

			ResetRigidbody();
		}

		private void DisposeCancellationToken()
		{
			_linkedCancellationTokenSource?.Cancel();
			_linkedCancellationTokenSource?.Dispose();
			_linkedCancellationTokenSource = null;

			_collisionTaskCompletedSource = null;
		}

		protected virtual void OnProjectileAwake() { }
		protected virtual void OnProjectileSpawn() { }
		protected virtual void OnProjectileDestroyed() { }
		protected virtual void OnProjectileDispose() { }
		protected virtual void OnProjectileRun() { }
		protected virtual void OnPause(bool isPaused) { }
		protected virtual void OnAnyCollision(Collision collision) { }
		protected virtual void OnOtherCollision(Collision collision) { }
		protected virtual void OnTargetCollision(Collision collision, IDamagable damageable) { }
	}
}
