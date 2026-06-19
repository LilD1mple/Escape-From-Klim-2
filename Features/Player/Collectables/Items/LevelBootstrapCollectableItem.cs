using EFK2.Features.GameFlow.Start;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Player.Collectables.Items
{
	public class LevelBootstrapCollectableItem : CollectableItem
	{
		private StartableService _startableService;

		[Inject]
		public void Construct(StartableService startableService)
		{
			_startableService = startableService;
		}

		protected override void OnItemCollected(Collider other)
		{
			_startableService.StartGame();
		}

		protected override void OnItemDespawned()
		{
			Destroy(gameObject);
		}
	}
}