using EFK2.Features.Player.Inventory.Items;
using System;

namespace EFK2.Features.Player.Inventory.Interfaces
{
	public interface IInventoryService
	{
		HandItem CurrentItem { get; }
		bool IsHasItem { get; }

		event Action<HandItem> OnItemEquipped;
		event Action<HandItem> OnItemUnequipped;

		bool TryEquipItem(HandItem item);
		bool TryUnequipCurrentItem();
	}
}
