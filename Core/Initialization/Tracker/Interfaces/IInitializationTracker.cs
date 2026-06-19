namespace EFK2.Core.Initialization.Tracker.Interfaces
{
	public interface IInitializationTracker
	{
		void MarkInitialized(object instance);
		bool IsInitialized(object instance);
	}
}
