using Cysharp.Threading.Tasks;
using EFK2.Core.Extensions;
using EFK2.Features.AI.Combat.Interfaces;
using EFK2.Features.Combat.PostEffects;
using EFK2.Features.Player.Container.Interfaces;
using EFK2.Features.Player.Healthing.Provider.Interfaces;
using EFK2.Features.Spawning.Handlers;
using EFK2.Features.Spawning.Handlers.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.AI.Combat
{
	public class KamikazeAttackExecutor : MonoBehaviour, IConfigurableAttackExecutor<KamikazeAttackData>
	{
		[SerializeField] private AssetReferenceGameObject _explosionPrefabReference;
		[SerializeField] private Transform _explosionPoint;
		[SerializeField, Min(1f)] private float _explosionLifeTime = 3f;

		private float _damage;
		private float _explosionRadius;

		private Transform _target;

		private IPoolObjectSpawner _poolObjectSpawner;
		private IPoolObjectDespawner _poolObjectDespawner;
		private IPlayerDamageProvider _damageProvider;

		[Inject]
		public void Construct(IPlayerContainer playerContainer, IPoolObjectSpawner poolObjectSpawner, IPoolObjectDespawner poolObjectDespawner, IPlayerDamageProvider playerDamageProvider)
		{
			_poolObjectSpawner = poolObjectSpawner;
			_poolObjectDespawner = poolObjectDespawner;
			_damageProvider = playerDamageProvider;
			_target = playerContainer.Player;
		}

		public void Configure(KamikazeAttackData data)
		{
			_damage = data.Damage;
			_explosionRadius = data.ExplosionRadius;
		}

		public void ExecuteAttack()
		{
			PerformDamage();

			SpawnExplosionAsync().Forget();
		}

		private async UniTask SpawnExplosionAsync()
		{
			var effect = await _poolObjectSpawner.SpawnAsync<ProjectilePostEffect>(_explosionPrefabReference, _explosionPoint.position, Quaternion.identity);

			IDespawnHandler despawnHandler = new DespawnHandler<ProjectilePostEffect>(_poolObjectDespawner, effect, _explosionLifeTime);

			despawnHandler.Despawn();
		}

		private void PerformDamage()
		{
			if (_explosionPoint.IsWithinDistanceSqr(_target, _explosionRadius))
			{
				_damageProvider.TakeDamage(_damage);
			}
		}
	}

	public readonly struct KamikazeAttackData
	{
		public KamikazeAttackData(float damage, float explosionRadius)
		{
			Damage = damage;
			ExplosionRadius = explosionRadius;
		}

		public float Damage { get; }
		public float ExplosionRadius { get; }
	}
}
