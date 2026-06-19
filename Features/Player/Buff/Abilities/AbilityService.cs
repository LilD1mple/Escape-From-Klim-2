using Cysharp.Threading.Tasks;
using EFK2.Features.Player.Buff.Abilities.Interfaces;
using EFK2.Features.Player.Buff.Builder.Interfaces;
using EFK2.Features.Player.Buff.Data;
using EFK2.Features.Player.Buff.Data.Models;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Buff.Abilities
{
	public sealed class AbilityService : IAbilityService, ITickable
	{
		private readonly Dictionary<string, AssetReferenceT<AbilityDefinition>> _abilityKeys;
		private readonly Dictionary<string, ActiveAbility> _activeAbilitiesMapping = new();
		private readonly List<ActiveAbility> _activeAbilities = new();

		private readonly IAbilityModelBuilder _abilityModelBuilder;

		public event Action<AbilityStateArgs> OnAbilityActivated;
		public event Action<AbilityStateArgs> OnAbilityDeactivated;

		[Inject]
		public AbilityService(IAbilityModelBuilder abilityModelBuilder, Dictionary<string, AssetReferenceT<AbilityDefinition>> abilityKeys)
		{
			_abilityModelBuilder = abilityModelBuilder;
			_abilityKeys = abilityKeys;
		}

		public void ActivateAbility(string abilityId, GameObject target)
		{
			ActivateAbilityAsync(abilityId, target).Forget();
		}

		public void Tick()
		{
			for (int i = 0; i < _activeAbilities.Count; i++)
			{
				ActiveAbility ability = _activeAbilities[i];

				ability.TimeRemaining -= Time.deltaTime;

				if (ability.TimeRemaining <= 0)
				{
					for (int j = 0; j < ability.Definition.Effects.Count; j++)
					{
						AbilityEffectModel effect = ability.Definition.Effects[j];

						effect.Revert(ability.Target);
					}

					OnAbilityDeactivated?.Invoke(new AbilityStateArgs(ability.Definition.AbilityID, ability.Definition.Duration, ability.Definition));

					_activeAbilitiesMapping.Remove(ability.Definition.AbilityID);
					_activeAbilities.RemoveAt(i);
				}
			}
		}

		private async UniTaskVoid ActivateAbilityAsync(string abilityId, GameObject target)
		{
			if (_abilityKeys.TryGetValue(abilityId, out var ability) == false || _activeAbilitiesMapping.ContainsKey(abilityId))
				return;

			AbilityModel model = await _abilityModelBuilder.BuildModelAsync(ability);

			for (int i = 0; i < model.Effects.Count; i++)
			{
				model.Effects[i].Apply(target);
			}

			ActiveAbility activeAbility = new ActiveAbility
			{
				Definition = model,
				Target = target,
				TimeRemaining = model.Duration
			};

			_activeAbilities.Add(activeAbility);
			_activeAbilitiesMapping.Add(abilityId, activeAbility);

			OnAbilityActivated?.Invoke(new AbilityStateArgs(model.AbilityID, model.Duration, model));
		}
	}

	internal sealed class ActiveAbility
	{
		public AbilityModel Definition;
		public GameObject Target;
		public float TimeRemaining;
	}
}
