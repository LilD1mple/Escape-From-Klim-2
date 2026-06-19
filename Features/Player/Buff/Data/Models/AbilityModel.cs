using System.Collections.Generic;
using UnityEngine;

namespace EFK2.Features.Player.Buff.Data.Models
{
	public sealed class AbilityModel
	{
		public AbilityModel(string id, float duration, Color color, IReadOnlyList<AbilityEffectModel> effects)
		{
			AbilityID = id;
			Duration = duration;
			Color = color;
			Effects = effects;
		}

		public string AbilityID { get; }
		public float Duration { get; }
		public Color Color { get; }
		public IReadOnlyList<AbilityEffectModel> Effects { get; }
	}
}
