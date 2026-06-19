namespace EFK2.Core.Initialization.Interfaces
{
	public interface IInitializable<TArgs>
	{
		void Initialize(TArgs args);
	}
}
