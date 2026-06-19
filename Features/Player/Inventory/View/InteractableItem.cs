using EFK2.Features.Player.Container.Interfaces;
using EFK2.Features.Player.Inventory.View.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Player.Inventory.View
{
	public class InteractableItem : MonoBehaviour
	{
		[Header("UI Settings")]
		[SerializeField] private Transform _uiAnchor;
		[SerializeField] private string _interactionTextKey;

		[Header("VFX Beacon Settings")]
		[SerializeField] private GameObject _interactionVFX;
		[SerializeField] private float _vfxMaxDistance = 20f;
		[SerializeField] private float _minVFXScale = 0.8f;
		[SerializeField] private float _maxVFXScale = 2.5f;

		private Transform _playerTransform;

		private IInteractableItemViewService _interactableUIService;

		public Vector3 AnchorPosition => _uiAnchor.position;
		public string InteractionTextKey => _interactionTextKey;
		public bool IsAvailableForInteraction { get; private set; } = true;

		private void Start()
		{
			if (IsAvailableForInteraction && _interactionVFX != null)
				_interactionVFX.SetActive(true);
			else if (_interactionVFX != null)
				_interactionVFX.SetActive(false);
		}

		private void OnEnable() => _interactableUIService.Register(this);
		private void OnDisable() => _interactableUIService.Unregister(this);

		private void Update()
		{
			if (IsAvailableForInteraction && _interactionVFX != null)
			{
				if (_interactionVFX.activeSelf == false)
					_interactionVFX.SetActive(true);

				float distance = Vector3.Distance(_playerTransform.position, transform.position);
				UpdateVFXScale(distance);
			}
		}

		[Inject]
		public void Construct(IInteractableItemViewService interactableUIService, IPlayerContainer playerContainer)
		{
			_interactableUIService = interactableUIService;
			_playerTransform = playerContainer.Player;
		}

		public void OnPickup()
		{
			IsAvailableForInteraction = false;

			if (_interactionVFX != null)
				_interactionVFX.SetActive(false);
		}

		public void OnDrop()
		{
			IsAvailableForInteraction = true;

			if (_interactionVFX != null)
				_interactionVFX.SetActive(true);
		}

		private void UpdateVFXScale(float currentDistance)
		{
			float normalizedDistance = Mathf.Clamp01(currentDistance / _vfxMaxDistance);
			float scale = Mathf.Lerp(_minVFXScale, _maxVFXScale, normalizedDistance);

			_interactionVFX.transform.localScale = new Vector3(scale, scale, scale);
		}
	}
}
