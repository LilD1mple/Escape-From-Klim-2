using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Combat.Projectiles.Factory.Interfaces
{
	public interface IProjectileSpawner
	{
		UniTask<Projectile> SpawnAsync(AssetReferenceGameObject prefabReference, MovementArgs movementArgs, Vector3 position, Quaternion rotation);
	}
}
