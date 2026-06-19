namespace EFK2.Core.Initialization.Awaiter.Interfaces
{
	public interface ISceneInitializationNotifier
	{
		void Reset();
		void SignalCompletion();
	}
}
