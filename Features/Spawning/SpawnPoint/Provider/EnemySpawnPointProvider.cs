using EFK2.Features.Spawning.SpawnPoints.Provider.Interfaces;
using System.Collections.Generic;
using UnityEngine;

namespace EFK2.Features.Spawning.SpawnPoints.Provider
{
	public class EnemySpawnPointProvider : MonoBehaviour, IEnemySpawnPointProvider
	{
		[SerializeField] private List<SpawnPoint> _enemySpawnPoints;

		public IReadOnlyList<SpawnPoint> SpawnPoints => _enemySpawnPoints;
	}
}
