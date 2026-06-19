using EFK2.Features.Player.Collectables.Items;

namespace EFK2.Features.Player.Collectables.Placer.Scheduler.Interfaces
{
	public interface ICollectableItemScheduler
	{
		void Tick(float deltaTime);
		void OnItemCollected(CollectableItem item);
	}
}
