using EFK2.Features.Player.Buff.Data.Effects;
using EFK2.Features.Player.Buff.Stats;
using EFK2.Features.Player.Buff.Stats.Interfaces;
using UnityEngine;

namespace EFK2.Features.Player.Buff.Data.Models
{
	public sealed class ModifyFloatStatEffectModel : AbilityEffectModel
	{
		public ModifyFloatStatEffectModel(ModifyFloatStatEffect effectAsset)
		{
			StatID = effectAsset.StatID;
			Value = effectAsset.Value;
			Type = effectAsset.Type;
		}

		public string StatID { get; }
		public float Value { get; }
		public ModifierType Type { get; }

		public override void Apply(GameObject target)
		{
			var statSystem = target.GetComponentInChildren<IStatSystem>(true);
			statSystem?.GetStat<float>(StatID)?.AddModifier(new StatModifier<float>(Value, Type));
		}

		public override void Revert(GameObject target)
		{
			var statSystem = target.GetComponentInChildren<IStatSystem>(true);
			statSystem?.GetStat<float>(StatID)?.RemoveModifier(new StatModifier<float>(Value, Type));
		}
	}
}
