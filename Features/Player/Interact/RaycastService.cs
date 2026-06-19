using EFK2.Core.Extensions;
using EFK2.Features.Player.Container.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Player.Interact
{
	public class RaycastService : MonoBehaviour, IRaycastService
	{
		[Header("Raycast Layer")]
		[SerializeField] private LayerMask _layerMask;

		[Header("Raycast Settings")]
		[SerializeField] private float _raycastDistance = 2f;
		[SerializeField] private float _raycastRadius = 0.02f;

		private Camera _raycastCamera;

		[Inject]
		public void Construct(IPlayerContainer playerContainer)
		{
			_raycastCamera = playerContainer.PlayerCamera;
		}

		public void Raycast()
		{
			TryInteract();
		}

		private void TryInteract()
		{
			if (_raycastCamera.OverlapSphere(_raycastRadius, _raycastDistance, _layerMask, out var raycast))
			{
				if (raycast.TryFindComponent(out IInteractable interactable))
				{
					interactable.Interact();
				}
			}
		}
	}
}