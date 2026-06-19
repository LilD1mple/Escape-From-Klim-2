using UnityEngine;

namespace EFK2.Features.Spawning.Pooling.Interfaces
{
    public interface IPoolObjectDespawner
    {
        void Despawn(GameObject instance);
        void Despawn(GameObject instance, float delay);
    }
}
