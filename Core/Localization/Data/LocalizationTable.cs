using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFK2.Core.Localization
{
	[CreateAssetMenu(fileName = "NewLocalizationTable", menuName = "Game/Localization/Localization Table")]
	public class LocalizationTable : ScriptableObject
	{
		[SerializeField] private Language _language;
		[SerializeField] private List<Entry> _entries;

		public Language Language => _language;
		public IReadOnlyList<Entry> Entries => _entries;

		private Dictionary<string, string> _lookup;

		public string GetValue(string key)
		{
			if (_lookup == null)
			{
				_lookup = new Dictionary<string, string>();
				foreach (var entry in Entries)
				{
					_lookup[entry.Key] = entry.Value;
				}
			}

			bool result = _lookup.TryGetValue(key, out var value);

			return result ? value : default;
		}
	}

	[Serializable]
	public class Entry
	{
		public string Key;
		[TextArea(2, 5)]
		public string Value;
	}
}
