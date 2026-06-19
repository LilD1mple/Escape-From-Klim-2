using UnityEngine;

namespace EFK2.Features.Spawning.Pooling
{
	public class PoolableObjectTracker : MonoBehaviour
	{
		public bool IsInPool { get; private set; }

		public void OnSpawn() => IsInPool = false;
		public void OnDespawn() => IsInPool = true;
	}
}
