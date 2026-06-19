using EFK2.Features.Spawning.Return.Interfaces;
using EFK2.Features.Spawning.SpawnPoints.Provider;
using UnityEngine;

namespace EFK2.Features.Spawning.Return
{
	[RequireComponent(typeof(Collider))]
	public class OutOfBoundsTrigger : MonoBehaviour
	{
		[SerializeField] private EnemySpawnPointProvider _pointProvider;

		private IEnemyReturnService _returnService;

		private void Awake()
		{
			_returnService = new EnemyReturnService(_pointProvider);
		}

		private void OnTriggerEnter(Collider other)
		{
			if (other.TryGetComponent<IReturnable>(out var returnableEntity))
			{
				_returnService.Return(returnableEntity);
			}
		}
	}
}
