using EFK2.Features.Difficulties.Data.Configurations;
using EFK2.Features.Difficulties.Data.Configurations.Enemies;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using ZLinq;

namespace EFK2.Features.Difficulties.Data
{
	[CreateAssetMenu(fileName = "NewDifficultLevel", menuName = "Game/Difficult/Difficult Level")]
	public class DifficultLevelConfiguration : ScriptableObject
	{
		[Header("Main")]
		[SerializeField] private string _difficultName = "New Difficult";
		[SerializeField] private AssetReferenceT<DifficultLevelConfiguration> _selfReference;

		[Header("Player")]
		[SerializeField, Min(1)] private float _playerHealth;

		[Header("Spawn Settings")]
		[SerializeField, Min(0)] private float _enemySpawnDelay;
		[SerializeField, Min(0)] private float _itemSpawnInterval;

		[Header("Characters Settings")]
		[SerializeField] private List<BaseEnemyConfig> _enemyConfigs;

		[Header("Spells Settings")]
		[SerializeField] private List<BaseSpellConfig> _spellConfigs;

		[Header("Enables")]
		[SerializeField] private bool _enableSpawnItems = true;
		[SerializeField] private bool _enableSpecialSkills = true;

		public string Key => _selfReference.AssetGUID;
		public string DifficultName => _difficultName;

		public float EnemySpawnDelay => _enemySpawnDelay;
		public float ItemSpawnInterval => _itemSpawnInterval;
		public float PlayerHealth => _playerHealth;

		public bool EnableSpawnItems => _enableSpawnItems;
		public bool EnableSpecialSkills => _enableSpecialSkills;

		public BaseEnemyConfig GetEnemyConfigByName(string name) => _enemyConfigs.AsValueEnumerable().FirstOrDefault(n => n.EnemyName == name);

		public BaseSpellConfig GetSpellConfigByName(string name) => _spellConfigs.AsValueEnumerable().FirstOrDefault(n => n.SpellName == name);
	}
}