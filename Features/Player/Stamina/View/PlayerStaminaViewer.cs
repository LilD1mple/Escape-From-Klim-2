using DG.Tweening;
using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Features.Player.Stamina.View
{
	public class PlayerStaminaViewer : MonoBehaviour, IEventReceiver<StaminaChangedSignal>
	{
		[Header("Source")]
		[SerializeField] private Image _staminaBar;

		[Header("Settings")]
		[SerializeField, Min(0f)] private float _duration;

		private EventBus _eventBus;

		private readonly UniqueId _uniqueId = new();

		private const int MinStamina = 0;

		public UniqueId Id => _uniqueId;

		private void OnEnable()
		{
			_eventBus.Subscribe(this);
		}

		private void OnDisable()
		{
			_eventBus.Unsubscribe(this);
		}

		[Inject]
		public void Construct(EventBus eventBus)
		{
			_eventBus = eventBus;
		}

		public void OnEvent(StaminaChangedSignal @event)
		{
			_staminaBar.DOFillAmount(Mathf.InverseLerp(MinStamina, @event.MaxStamina, @event.CurrentStamina), _duration / 2);
		}
	}
}