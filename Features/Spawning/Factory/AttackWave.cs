using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.GameFlow.LevelManagment
{
	[CreateAssetMenu(fileName = "NewAttackWave", menuName = "Game/Level/Attack Wave")]
	public class AttackWave : ScriptableObject
	{
		[Header("Enemies")]
		[SerializeField] private List<EnemyType> _enemyOnWaves;

		public List<EnemyType> EnemyOnWaves => _enemyOnWaves;
	}

	[Serializable]
	public sealed class EnemyType
	{
		[SerializeField] private AssetReferenceGameObject _enemyReference;
		[SerializeField, Min(0)] private int _enemiesCountShouldBeSpawned;

		public AssetReferenceGameObject EnemyReference => _enemyReference;
		public int EnemiesCountShouldBeSpawned => _enemiesCountShouldBeSpawned;
	}
}