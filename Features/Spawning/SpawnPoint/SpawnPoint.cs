using UnityEngine;

namespace EFK2.Features.Spawning.SpawnPoints
{
	public abstract class SpawnPoint : MonoBehaviour
	{
		public abstract void OnObjectSpawned();
	}
}