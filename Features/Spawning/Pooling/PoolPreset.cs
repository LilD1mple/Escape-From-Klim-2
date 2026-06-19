using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Spawning.Pooling
{
	[CreateAssetMenu(fileName = "NewPoolPreset", menuName = "Game/Pooling/Pool Preset")]
	public class PoolPreset : ScriptableObject
	{
		[SerializeField] private List<Entry> _poolPresets;

		public List<Entry> PoolPresets => _poolPresets;
	}

	[Serializable]
	public sealed class Entry
	{
		[SerializeField] private AssetReferenceGameObject _prefabReference;
		[SerializeField, Min(0)] private int _prewarmCount = 5;
		[SerializeField, Min(1)] private int _capacity = 20;

		public AssetReferenceGameObject PrefabReference => _prefabReference;

		public int PrewarmCount => _prewarmCount;
		public int Capacity => _capacity;
	}
}
