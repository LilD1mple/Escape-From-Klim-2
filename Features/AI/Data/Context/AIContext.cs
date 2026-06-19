using System.Collections.Generic;

namespace EFK2.Features.AI.Data.Context
{
	public sealed class AIContext
	{
		private readonly Dictionary<string, object> _blackboard = new();

		public void Add<T>(string key, T value)
		{
			if (_blackboard.ContainsKey(key))
				return;

			_blackboard.Add(key, value);
		}

		public T Get<T>(string key)
		{
			return _blackboard.TryGetValue(key, out var value) ? (T)value : default;
		}

		public void Remove(string key)
		{
			if (_blackboard.ContainsKey(key))
				return;

			_blackboard.Remove(key);
		}
	}
}
