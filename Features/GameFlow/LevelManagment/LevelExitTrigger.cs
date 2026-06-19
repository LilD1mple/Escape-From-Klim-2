using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using UnityEngine;
using Zenject;

namespace EFK2.Features.GameFlow.LevelManagment
{
	public class LevelExitTrigger : MonoBehaviour, IEventReceiver<AllWavesCompleteSignal>
	{
		[SerializeField] private GameObject _exitZone;

		private EventBus _eventBus;

		private readonly UniqueId _uniqueId = new();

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

		public void OnEvent(AllWavesCompleteSignal @event)
		{
			_exitZone.SetActive(true);
		}
	}
}
