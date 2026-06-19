using System;
using System.Collections;
using System.Collections.Generic;

namespace EFK2.Core.Providers.Asset.Caching
{
	public sealed class LRUCache<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>
	{
		private readonly int _capacity;
		private readonly Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>> _cache;
		private readonly LinkedList<KeyValuePair<TKey, TValue>> _lruList;

		public event Action<TValue> ItemEject;

		public LRUCache(int capacity)
		{
			if (capacity <= 0)
				throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");

			_capacity = capacity;
			_cache = new Dictionary<TKey, LinkedListNode<KeyValuePair<TKey, TValue>>>(capacity);
			_lruList = new LinkedList<KeyValuePair<TKey, TValue>>();
		}

		public bool TryGetValue(TKey key, out TValue value)
		{
			if (_cache.TryGetValue(key, out var node))
			{
				_lruList.Remove(node);
				_lruList.AddFirst(node);
				value = node.Value.Value;
				return true;
			}

			value = default;
			return false;
		}

		public void Add(TKey key, TValue value)
		{
			if (_cache.TryGetValue(key, out var existingNode))
			{
				_lruList.Remove(existingNode);
				existingNode.Value = new KeyValuePair<TKey, TValue>(key, value);
				_lruList.AddFirst(existingNode);
				return;
			}

			if (_cache.Count >= _capacity)
			{
				var lastNode = _lruList.Last;
				_cache.Remove(lastNode.Value.Key);
				_lruList.RemoveLast();

				ItemEject?.Invoke(lastNode.Value.Value);
			}

			var newNode = new LinkedListNode<KeyValuePair<TKey, TValue>>(new KeyValuePair<TKey, TValue>(key, value));
			_lruList.AddFirst(newNode);
			_cache.Add(key, newNode);
		}

		public void Remove(TKey key)
		{
			if (_cache.TryGetValue(key, out var node))
			{
				_lruList.Remove(node);
				_cache.Remove(key);
			}
		}

		public bool ContainsKey(TKey key)
		{
			return _cache.ContainsKey(key);
		}

		public void Clear()
		{
			_lruList.Clear();
			_cache.Clear();
		}

		public Enumerator GetEnumerator()
		{
			return new Enumerator(_lruList);
		}

		IEnumerator<KeyValuePair<TKey, TValue>> IEnumerable<KeyValuePair<TKey, TValue>>.GetEnumerator()
		{
			return GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public struct Enumerator : IEnumerator<KeyValuePair<TKey, TValue>>
		{
			private LinkedList<KeyValuePair<TKey, TValue>>.Enumerator _linkedListEnumerator;

			internal Enumerator(LinkedList<KeyValuePair<TKey, TValue>> list)
			{
				_linkedListEnumerator = list.GetEnumerator();
			}

			public KeyValuePair<TKey, TValue> Current => _linkedListEnumerator.Current;
			object IEnumerator.Current => Current;
			public void Dispose() => _linkedListEnumerator.Dispose();
			public bool MoveNext() => _linkedListEnumerator.MoveNext();
			public void Reset() => ((IEnumerator)_linkedListEnumerator).Reset();
		}
	}
}
