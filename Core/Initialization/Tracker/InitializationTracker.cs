using EFK2.Core.Initialization.Tracker.Interfaces;
using System;
using System.Collections.Generic;

namespace EFK2.Core.Initialization.Tracker
{
	public sealed class InitializationTracker : IInitializationTracker
	{
		private readonly HashSet<WeakReference> _initializedInstances = new();

		public void MarkInitialized(object instance)
		{
			if (instance != null)
			{
				_initializedInstances.Add(new WeakReference(instance));
			}
		}

		public bool IsInitialized(object instance)
		{
			if (instance == null)
				return false;

			foreach (var weakRef in _initializedInstances)
			{
				if (weakRef.Target == instance)
				{
					return true;
				}
			}

			return false;
		}
	}
}
