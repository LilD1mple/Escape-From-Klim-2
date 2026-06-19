using EFK2.Core.Events.Interfaces;
using EFK2.Features.Player.Collectables.Items;

namespace EFK2.Core.Events.Signals
{
	public readonly struct CollectableItemDespawnedSignal : IEvent
	{
		public CollectableItemDespawnedSignal(CollectableItem collectableItem)
		{
			CollectableItem = collectableItem;
		}

		public CollectableItem CollectableItem { get; }
	}
}
