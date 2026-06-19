using EFK2.Core.Events;
using EFK2.Core.Events.Signals;
using EFK2.Features.Player.Container.Interfaces;
using EFK2.Features.Player.Healthing;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Player.Collectables.Items
{
	public class HealCollectableItem : CollectableItem
	{
		[Header("Heal")]
		[SerializeField, Min(0f)] private float _healScore;

		private Health _target;
		private EventBus _eventBus;

		[Inject]
		public void Construct(IPlayerContainer playerContainer, EventBus eventBus)
		{
			_target = playerContainer.Health;
			_eventBus = eventBus;
		}

		protected override void OnItemCollected(Collider other)
		{
			base.OnItemCollected(other);

			HealPlayer();

			RaiseSignals();
		}

		private void HealPlayer()
		{
			_target.Heal(_healScore);
		}

		private void RaiseSignals()
		{
			_eventBus.Raise(new CollectableItemDespawnedSignal(this));
		}
	}
}
