using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using EFK2.Features.Player.Inputs;
using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.GameFlow.Pause
{
	public class PauseStateSwitcher : MonoBehaviour, IEventReceiver<PlayerDiedSignal>
	{
		private bool _canShowPause = true;

		private PauseService _pauseService;
		private EventBus _eventBus;

		private IInputEventProvider _inputProvider;

		private readonly UniqueId _uniqueId = new();

		public UniqueId Id => _uniqueId;

		private void OnEnable()
		{
			_eventBus.Subscribe(this);

			_inputProvider.SubscribeKeyDown(InputConstants.PauseKey, RaisePauseSwitch);
		}

		private void OnDisable()
		{
			_eventBus.Unsubscribe(this);

			_inputProvider.UnsubscribeKeyDown(InputConstants.PauseKey, RaisePauseSwitch);
		}

		private void OnApplicationFocus(bool focus)
		{
			if (focus == false && _pauseService.IsPaused == false)
				RaisePauseSwitch();
		}

		[Inject]
		public void Construct(PauseService pauseService, EventBus eventBus, IInputEventProvider inputProvider)
		{
			_pauseService = pauseService;
			_inputProvider = inputProvider;
			_eventBus = eventBus;
		}

		public void OnEvent(PlayerDiedSignal @event)
		{
			_canShowPause = false;
		}

		private void RaisePauseSwitch()
		{
			if (_canShowPause == false)
				return;

			_pauseService.TogglePause();
		}
	}
}