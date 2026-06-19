using EFK2.Features.Player.Buff.Stats.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFK2.Features.Player.Buff.Stats
{
	public class StatSystem : MonoBehaviour, IStatSystem
	{
		[SerializeField] private List<StatDefinition> _floatStats;

		private readonly Dictionary<string, object> _stats = new();

		private void Awake()
		{
			InstallValues();
		}

		public IStat<T> GetStat<T>(string id)
		{
			if (_stats.TryGetValue(id, out var statObject))
			{
				if (statObject is IStat<T> stat)
				{
					return stat;
				}
				else
				{
					Debug.LogError($"Стат с ключом '{id}' найден, но его тип ({statObject.GetType()}) не соответствует запрошенному ({typeof(IStat<T>)}).", this);
					return null;
				}
			}

			Debug.LogWarning($"Стат с ключом '{id}' не найден в StatSystem на объекте '{gameObject.name}'.", this);
			return null;
		}

		private void InstallValues()
		{
			for (int i = 0; i < _floatStats.Count; i++)
			{
				StatDefinition statDef = _floatStats[i];

				_stats[statDef.ID] = new Stat<float>(statDef.BaseValue);
			}
		}
	}

	[Serializable]
	public sealed class StatDefinition
	{
		[SerializeField] private string _statId;
		[SerializeField] private float _baseValue;

		public string ID => _statId;
		public float BaseValue => _baseValue;
	}
}
