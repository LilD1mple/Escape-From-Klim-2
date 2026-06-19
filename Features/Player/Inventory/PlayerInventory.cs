using EFK2.Features.Player.Inventory.Interfaces;
using EFK2.Features.Player.Inventory.Items;
using System;

namespace EFK2.Features.Player.Inventory
{
	public sealed class PlayerInventory : IInventoryService
	{
		public event Action<HandItem> OnItemEquipped;
		public event Action<HandItem> OnItemUnequipped;

		public HandItem CurrentItem { get; private set; }
		public bool IsHasItem => CurrentItem != null;

		public bool TryEquipItem(HandItem item)
		{
			if (IsHasItem)
			{
				if (TryUnequipCurrentItem() == false)
				{
					return false;
				}
			}

			CurrentItem = item;
			OnItemEquipped?.Invoke(item);
			return true;
		}

		public bool TryUnequipCurrentItem()
		{
			if (IsHasItem == false)
			{
				return false;
			}

			var itemToUnequip = CurrentItem;
			CurrentItem = null;
			OnItemUnequipped?.Invoke(itemToUnequip);
			return true;
		}
	}
}