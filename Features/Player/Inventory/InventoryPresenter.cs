using EFK2.Features.Player.Container.Interfaces;
using EFK2.Features.Player.Inputs;
using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using EFK2.Features.Player.Inventory.Interfaces;
using EFK2.Features.Player.Inventory.Items;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Player.Inventory
{
	public class InventoryPresenter : MonoBehaviour
	{
		[Header("Item Muzzle")]
		[SerializeField] private Transform _itemHolder;

		private Camera _mainCamera;

		private IInventoryService _inventoryService;
		private IInputEventProvider _inputEventProvider;

		[Inject]
		public void Construct(IInventoryService inventoryService, IPlayerContainer playerContainer, IInputEventProvider inputEventProvider)
		{
			_inventoryService = inventoryService;
			_inputEventProvider = inputEventProvider;
			_mainCamera = playerContainer.PlayerCamera;
		}

		private void OnEnable()
		{
			_inventoryService.OnItemEquipped += HandleItemEquip;
			_inventoryService.OnItemUnequipped += HandleItemUnequip;

			_inputEventProvider.SubscribeKeyDown(InputConstants.ThrowKey, () => _inventoryService.TryUnequipCurrentItem());
		}

		private void OnDisable()
		{
			_inventoryService.OnItemEquipped -= HandleItemEquip;
			_inventoryService.OnItemUnequipped -= HandleItemUnequip;

			_inputEventProvider.UnsubscribeKeyDown(InputConstants.ThrowKey, () => _inventoryService.TryUnequipCurrentItem());
		}

		private void HandleItemEquip(HandItem item)
		{
			item.Pickup(_itemHolder);
		}

		private void HandleItemUnequip(HandItem item)
		{
			item.transform.SetPositionAndRotation(_mainCamera.transform.position + _mainCamera.transform.forward, _mainCamera.transform.rotation);

			item.Drop();
		}
	}
}