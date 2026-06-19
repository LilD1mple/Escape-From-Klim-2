namespace EFK2.Core.Events.Interfaces
{
	public interface IEventReceiver<T> : IBaseEventReceiver where T : struct, IEvent
	{
		void OnEvent(T @event);
	}
}
