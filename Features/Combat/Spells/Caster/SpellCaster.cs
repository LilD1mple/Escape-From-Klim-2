using Cysharp.Threading.Tasks;
using EFK2.Features.Combat.Spells.Caster.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Combat.Spells.Caster
{
	public sealed class SpellCaster : ISpellCaster
	{
		private readonly AssetReferenceGameObject _spellPrefabRef;
		private readonly Transform _spawnPoint;

		private readonly IPoolObjectSpawner _spawner;

		public SpellCaster(IPoolObjectSpawner spawner, AssetReferenceGameObject spellPrefabRef, Transform spawnPoint)
		{
			_spawner = spawner;
			_spellPrefabRef = spellPrefabRef;
			_spawnPoint = spawnPoint;
		}

		public async UniTask CastAsync(float damage)
		{
			var spell = await _spawner.SpawnAsync<Spell>(_spellPrefabRef, _spawnPoint.position, Quaternion.identity);

			spell.SetDamage(damage);
		}
	}
}
