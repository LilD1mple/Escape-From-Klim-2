using EFK2.Features.Player.Interact;
using EFK2.Features.Player.Inventory.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Player.Inventory.Items
{
	[SelectionBase]
	[RequireComponent(typeof(Rigidbody))]
	public abstract class HandItem : MonoBehaviour, IInteractable
	{
		[Header("Local Position")]
		[SerializeField] private ItemHandData _handData;

		private Collider _collider;
		private Rigidbody _rigidbody;

		private IInventoryService _inventoryService;

		public bool IsPicked { get; protected set; } = false;

		public ItemHandData ItemHandData => _handData;

		public Rigidbody Rigidbody => _rigidbody;

		private void Start()
		{
			_rigidbody = GetComponent<Rigidbody>();

			_collider = GetComponent<Collider>();

			_handData.startScale = transform.lossyScale;

			OnStarted();
		}

		private void OnDestroy()
		{
			OnItemDestroyed();
		}

		[Inject]
		public void Construct(IInventoryService inventoryService)
		{
			_inventoryService = inventoryService;
		}

		public void Interact()
		{
			_inventoryService.TryEquipItem(this);
		}

		public void Pickup(Transform itemHolder)
		{
			transform.parent = itemHolder;
			transform.localPosition = _handData.localPosition;
			transform.localEulerAngles = _handData.localRotation;
			transform.localScale = _handData.localScale;

			_rigidbody.isKinematic = true;
			_collider.enabled = false;

			IsPicked = true;

			OnItemPicked();
		}

		public void Drop()
		{
			transform.parent = null;
			transform.localScale = _handData.startScale;

			_rigidbody.isKinematic = false;
			_collider.enabled = true;
			_rigidbody.AddForce(transform.forward * _handData.throwItemForce, ForceMode.Impulse);

			IsPicked = false;

			OnItemThrowed();
		}

		public virtual void OnItemPicked() { }
		public virtual void OnItemThrowed() { }
		protected virtual void OnItemInteract() { }
		protected virtual void OnItemDestroyed() { }
		protected virtual void OnStarted() { }
	}
}