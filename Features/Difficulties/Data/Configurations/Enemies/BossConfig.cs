using UnityEngine;

namespace EFK2.Features.Difficulties.Data.Configurations.Enemies
{
	[CreateAssetMenu(fileName = "NewBossConfig", menuName = "Game/Difficult/Enemies/Boss Config")]
	public class BossConfig : BaseEnemyConfig
	{
		[Header("Boss Specific")]
		[SerializeField] private float _specialAttackDamage;

		public float SpecialAttackDamage => _specialAttackDamage;
	}
}
