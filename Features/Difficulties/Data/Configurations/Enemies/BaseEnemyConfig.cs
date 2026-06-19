using UnityEngine;

namespace EFK2.Features.Difficulties.Data.Configurations.Enemies
{
	public abstract class BaseEnemyConfig : ScriptableObject
	{
		[Header("Body")]
		[SerializeField] private string _enemyName;
		[SerializeField] private float _movementSpeed;
		[SerializeField] private float _maxEnemyHealth;

		[Header("Attack")]
		[SerializeField] private float _damage;
		[SerializeField] private float _maxAttackDistance;

		public string EnemyName => _enemyName;
		public float Damage => _damage;
		public float MovementSpeed => _movementSpeed;
		public float MaxAttackDistance => _maxAttackDistance;
		public float MaxEnemyHealth => _maxEnemyHealth;
	}
}
