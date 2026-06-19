using EFK2.Features.Player.Buff.Data.Models;
using System;
using UnityEngine;

namespace EFK2.Features.Player.Buff.Abilities.Interfaces
{
	public interface IAbilityService
	{
		event Action<AbilityStateArgs> OnAbilityActivated;
		event Action<AbilityStateArgs> OnAbilityDeactivated;

		void ActivateAbility(string abilityId, GameObject target);
	}
}
