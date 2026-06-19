using Cysharp.Threading.Tasks;
using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Core.Localization.Interfaces;
using EFK2.Features.Player.Container.Interfaces;
using EFK2.Features.Player.Inventory.View.Factory.Interfaces;
using EFK2.Features.Player.Inventory.View.Interfaces;
using EFK2.Features.Settings;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Inventory.View
{
	public sealed class InteractableItemViewService : IInteractableItemViewService, IAsyncInitializable, IInitializable, IDisposable, ITickable, IEventReceiver<InputKeyChangedSignal>
	{
		private bool _isInitialized = false;

		private string _interactionKey = "E";

		private InteractableItemView _currentView;

		private InteractableItem _closestItem;

		private readonly Transform _playerTransform;
		private readonly Camera _playerCamera;
		private readonly Canvas _renderCanvas;

		private readonly AssetReferenceGameObject _viewReference;

		private readonly EventBus _eventBus;
		private readonly UniqueId _uniqueId = new();

		private readonly ILocalizationService _localizationService;

		private readonly IInteractableItemViewCreator _interactableItemViewCreator;
		private readonly IInteractableItemViewReleaser _interactableItemViewReleaser;

		private readonly List<InteractableItem> _registeredItems = new();

		private const float MaxDistance = 99f;

		public UniqueId Id => _uniqueId;

		[Inject]
		public InteractableItemViewService(EventBus eventBus, IPlayerContainer playerContainer, ILocalizationService localizationService, IInteractableItemViewCreator interactableItemViewCreator, IInteractableItemViewReleaser interactableItemViewReleaser, AssetReferenceGameObject viewReference, Canvas renderCanvas)
		{
			_eventBus = eventBus;
			_playerCamera = playerContainer.PlayerCamera;
			_playerTransform = playerContainer.Player;
			_localizationService = localizationService;
			_interactableItemViewCreator = interactableItemViewCreator;
			_interactableItemViewReleaser = interactableItemViewReleaser;
			_viewReference = viewReference;
			_renderCanvas = renderCanvas;
		}

		public async UniTask InitializeAsync()
		{
			await InstantiateViewAsync();
		}

		public void Initialize()
		{
			_eventBus.Subscribe(this);
		}

		public void Dispose()
		{
			if (_currentView != null)
				_interactableItemViewReleaser.ReleaseView(_currentView.gameObject);

			_eventBus.Unsubscribe(this);
		}

		public void Tick()
		{
			if (_isInitialized == false)
				return;

			FindClosestItem();
			UpdateUI();
		}

		public void Register(InteractableItem item) => _registeredItems.Add(item);
		public void Unregister(InteractableItem item) => _registeredItems.Remove(item);

		public void OnEvent(InputKeyChangedSignal @event)
		{
			if (@event.Key == SettingsKeys.InteractKey)
			{
				_interactionKey = @event.KeyCode.ToString();
			}
		}

		private async UniTask InstantiateViewAsync()
		{
			_currentView = await _interactableItemViewCreator.CreateViewAsync(_viewReference, _renderCanvas.transform);

			_currentView.Initialize(_playerCamera, new Vector3(0, 0.2f, 0));

			_isInitialized = true;
		}

		private void FindClosestItem()
		{
			_closestItem = null;
			float minDistance = 3f;

			foreach (var item in _registeredItems)
			{
				if (item.IsAvailableForInteraction == false)
					continue;

				float distance = Vector3.Distance(_playerTransform.position, item.AnchorPosition);
				if (distance < minDistance)
				{
					minDistance = distance;
					_closestItem = item;
				}
			}
		}

		private void UpdateUI()
		{
			if (_closestItem != null)
			{
				string rawText = _localizationService.GetLocalizedValue(_closestItem.InteractionTextKey);
				string formattedText = string.Format(rawText, _interactionKey);
				_currentView.SetText(formattedText);

				float distance = Vector3.Distance(_playerTransform.position, _closestItem.AnchorPosition);

				_currentView.UpdateVisuals(_closestItem.AnchorPosition, distance);
			}
			else
			{
				_currentView.UpdateVisuals(_playerTransform.position, MaxDistance);
			}
		}
	}
}
