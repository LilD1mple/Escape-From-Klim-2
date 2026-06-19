using System.Collections.Generic;

namespace EFK2.Features.Spawning.SpawnPoints.Provider.Interfaces
{
	public interface IEnemySpawnPointProvider
	{
		IReadOnlyList<SpawnPoint> SpawnPoints { get; }
	}
}
