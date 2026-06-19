using Cysharp.Threading.Tasks;
using EFK2.Core.Extensions;
using EFK2.Features.AI.Combat.Interfaces;
using EFK2.Features.Combat.Projectiles;
using EFK2.Features.Spawning.Pooling.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Spawning
{
	public class ProjectileAttackExecutor : MonoBehaviour, IConfigurableAttackExecutor<EnemyProjectileAttackData>
	{
		[Header("Point")]
		[SerializeField] private Transform _point;

		private float _damage;

		private AssetReferenceGameObject _projectileReference;

		private IPoolObjectSpawner _poolObjectSpawner;

		[Inject]
		public void Construct(IPoolObjectSpawner poolObjectSpawner)
		{
			_poolObjectSpawner = poolObjectSpawner;
		}

		public void Configure(EnemyProjectileAttackData data)
		{
			_damage = data.Damage;
			_projectileReference = data.ProjectileReference;
		}

		public void ExecuteAttack()
		{
			InstantiateProjectileAsync().Forget();
		}

		private async UniTask InstantiateProjectileAsync()
		{
			if (_projectileReference.CheckAssetReferenceForNotNull() == false)
			{
				Debug.LogError($"[{nameof(ProjectileAttackExecutor)}] Попытка инстанцировать префаб по недействительному ключу.");
				return;
			}

			await _poolObjectSpawner.SpawnAsync<Projectile, float>(_projectileReference, _damage, _point.position, _point.rotation);
		}
	}

	public readonly struct EnemyProjectileAttackData
	{
		public EnemyProjectileAttackData(AssetReferenceGameObject projectileReference, float damage)
		{
			ProjectileReference = projectileReference;
			Damage = damage;
		}

		public AssetReferenceGameObject ProjectileReference { get; }
		public float Damage { get; }
	}
}