using EFK2.Features.Spawning.Handlers.Interfaces;
using EFK2.Features.Spawning.Pooling.Interfaces;
using UnityEngine;

namespace EFK2.Features.Spawning.Handlers
{
    public sealed class DespawnHandler<T> : IDespawnHandler where T : Component
    {
        private readonly float _delay;

        private readonly T _toDespawn;
        private readonly IPoolObjectDespawner _poolObjectDespawner;

        public DespawnHandler(IPoolObjectDespawner poolObjectDespawner, T toDespawn, float delay = 0f)
        {
            _poolObjectDespawner = poolObjectDespawner;
            _toDespawn = toDespawn;

            _delay = delay;
        }

        public void Despawn()
        {
            _poolObjectDespawner.Despawn(_toDespawn.gameObject, _delay);
        }
    }
}
