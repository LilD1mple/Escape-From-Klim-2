using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace EFK2.Features.AI.Data.Context.Holders
{
	public class AICallbackHolder : MonoBehaviour
	{
		[SerializeField] private List<CallbackEntry> _references;

		private Dictionary<string, UnityEvent> _lookup;

		public IReadOnlyDictionary<string, UnityEvent> References
		{
			get
			{
				_lookup ??= _references.ToDictionary(e => e.Key, e => e.Callback);

				return _lookup;
			}
		}
	}

	[Serializable]
	public sealed class CallbackEntry
	{
		[SerializeField] private string _key;
		[SerializeField] private UnityEvent _callback;

		public string Key => _key;
		public UnityEvent Callback => _callback;
	}
}
