using EFK2.Features.Difficulties.Interfaces;
using EFK2.Features.Player.Container.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Player.Healthing
{
	public class PlayerHealthSetter : MonoBehaviour
	{
		[Inject]
		public void Construct(IPlayerContainer playerContainer, IDifficultService difficultService)
		{
			SetPlayerMaxHealth(playerContainer.Health, difficultService.DifficultConfiguration.PlayerHealth);
		}

		private void SetPlayerMaxHealth(Health health, float maxHealth)
		{
			health.SetMaxHealth(maxHealth);
		}
	}
}