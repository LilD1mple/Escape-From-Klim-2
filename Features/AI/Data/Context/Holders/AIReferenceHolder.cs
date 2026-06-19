using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace EFK2.Features.AI.Data.Context.Holders
{
	public class AIReferenceHolder : MonoBehaviour
	{
		[SerializeField] private List<ReferenceEntry> _references;

		private Dictionary<string, Object> _lookup;

		public IReadOnlyDictionary<string, Object> References
		{
			get
			{
				_lookup ??= _references.ToDictionary(e => e.Key, e => e.Value);

				return _lookup;
			}
		}
	}

	[Serializable]
	public sealed class ReferenceEntry
	{
		[SerializeField] private string _key;
		[SerializeField] private Object _objectValue;

		public string Key => _key;
		public Object Value => _objectValue;
	}
}
