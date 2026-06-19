using EFK2.Features.Player.Buff.Data.Effects;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Player.Buff.Data
{
	[CreateAssetMenu(fileName = "New Ability", menuName = "Game/Abilities/Ability Definition")]
	public class AbilityDefinition : ScriptableObject
	{
		[SerializeField] private string _abilityId;
		[SerializeField] private float _duration;
		[SerializeField] private Color _color;
		[SerializeField] private List<AssetReferenceT<AbilityEffect>> _effects;

		public string AbilityID => _abilityId;
		public float Duration => _duration;
		public Color Color => _color;

		public IReadOnlyList<AssetReferenceT<AbilityEffect>> Effects => _effects;
	}
}
