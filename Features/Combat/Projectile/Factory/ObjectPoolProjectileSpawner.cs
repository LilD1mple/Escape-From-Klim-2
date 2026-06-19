using Cysharp.Threading.Tasks;
using EFK2.Features.Combat.Projectiles.Factory.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Combat.Projectiles.Factory
{
	public sealed class ObjectPoolProjectileSpawner : IProjectileSpawner
	{
		private readonly IPoolObjectSpawner _poolObjectSpawner;

		[Inject]
		public ObjectPoolProjectileSpawner(IPoolObjectSpawner poolObjectSpawner)
		{
			_poolObjectSpawner = poolObjectSpawner;
		}

		public async UniTask<Projectile> SpawnAsync(AssetReferenceGameObject prefabReference, MovementArgs movementArgs, Vector3 position, Quaternion rotation)
		{
			if (prefabReference == null || prefabReference.RuntimeKeyIsValid() == false)
			{
				Debug.LogError($"[{nameof(ObjectPoolProjectileSpawner)}] Попытка инстанцировать префаб по недействительному ключу.");
				return null;
			}

			return await _poolObjectSpawner.SpawnAsync<Projectile, MovementArgs>(prefabReference, movementArgs, position, rotation);
		}
	}
}
