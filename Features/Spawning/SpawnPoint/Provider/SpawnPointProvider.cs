using EFK2.Features.Spawning.SpawnPoints.Provider.Interfaces;
using System.Collections.Generic;
using UnityEngine;

namespace EFK2.Features.Spawning.SpawnPoints.Provider
{
	public class SpawnPointProvider : MonoBehaviour, ISpawnPointProvider
	{
		[SerializeField] private List<Transform> _spawnPoints;

		public IReadOnlyList<Transform> SpawnPoints => _spawnPoints;
	}
}
