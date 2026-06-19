using System.Collections.Generic;
using UnityEngine;

namespace EFK2.Features.Spawning.SpawnPoints.Provider.Interfaces
{
	public interface ISpawnPointProvider
	{
		IReadOnlyList<Transform> SpawnPoints { get; }
	}
}
