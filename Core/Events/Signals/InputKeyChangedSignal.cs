using EFK2.Core.Events.Interfaces;
using UnityEngine;

namespace EFK2.Core.Events.Signals
{
	public readonly struct InputKeyChangedSignal : IEvent
	{
		public InputKeyChangedSignal(string key, KeyCode keyCode)
		{
			Key = key;
			KeyCode = keyCode;
		}

		public string Key { get; }
		public KeyCode KeyCode { get; }
	}
}
