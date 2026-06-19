using EFK2.Core.Events;
using EFK2.Core.Events.Signals;
using EFK2.Features.Player.Buff.Abilities.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Player.Collectables.Items
{
	public class SpeedBuffCollectableItem : CollectableItem
	{
		private EventBus _eventBus;
		private IAbilityService _abilityService;

		private const string RapidFireId = "RapidFire";

		[Inject]
		public void Construct(IAbilityService abilityService, EventBus eventBus)
		{
			_eventBus = eventBus;
			_abilityService = abilityService;
		}

		protected override void OnItemCollected(Collider other)
		{
			base.OnItemCollected(other);

			ActivateAbility(other);

			RaiseEvents();
		}

		private void ActivateAbility(Collider other)
		{
			_abilityService.ActivateAbility(RapidFireId, other.gameObject);
		}

		private void RaiseEvents()
		{
			_eventBus.Raise(new CollectableItemDespawnedSignal(this));
		}
	}
}
