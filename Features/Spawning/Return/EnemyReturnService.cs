using EFK2.Core.Extensions;
using EFK2.Features.Spawning.Return.Interfaces;
using EFK2.Features.Spawning.SpawnPoints.Provider.Interfaces;
using UnityEngine;

namespace EFK2.Features.Spawning.Return
{
	public sealed class EnemyReturnService : IEnemyReturnService
	{
		private readonly IEnemySpawnPointProvider _spawnPointProvider;

		public EnemyReturnService(IEnemySpawnPointProvider spawnPointProvider)
		{
			_spawnPointProvider = spawnPointProvider;
		}

		public void Return(IReturnable returnable)
		{
			var points = _spawnPointProvider.SpawnPoints;

			if (points == null || points.Count == 0)
			{
				Debug.LogError($"[{nameof(EnemyReturnService)}] Нет точек для возврата!");
				return;
			}

			var point = points.PickRandomElementInCollection();

			returnable.ResetAndTeleport(point.transform.position);
		}
	}
}
