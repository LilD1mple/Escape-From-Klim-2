using UnityEngine;

namespace EFK2.Features.Player.Buff.Data.Models
{
	public abstract class AbilityEffectModel
	{
		public abstract void Apply(GameObject target);
		public abstract void Revert(GameObject target);
	}
}
