namespace EFK2.Features.Player.Inventory.View.Interfaces
{
	public interface IInteractableItemViewService
	{
		void Register(InteractableItem item);
		void Unregister(InteractableItem item);
	}
}
