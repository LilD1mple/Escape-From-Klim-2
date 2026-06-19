using UnityEngine;

namespace EFK2.Features.Difficulties.Data.Configurations
{
	public abstract class BaseSpellConfig : ScriptableObject
	{
		[SerializeField] private string _spellName;
		[SerializeField] private float _damage;
		[SerializeField] private float _regenerationTime;

		public string SpellName => _spellName;
		public float Damage => _damage;
		public float RegenerationTime => _regenerationTime;
	}
}
