using UnityEngine;

namespace EFK2.Features.Player.Buff.Data.Effects
{
	[CreateAssetMenu(fileName = "New ModifyFloatStat Effect", menuName = "Game/Abilities/Effects/Modify Float Stat")]
	public class ModifyFloatStatEffect : AbilityEffect
	{
		[SerializeField] private string _statId;
		[SerializeField] private float _value;
		[SerializeField] private ModifierType _modifierType;

		public string StatID => _statId;
		public float Value => _value;

		public ModifierType Type => _modifierType;
	}
}
