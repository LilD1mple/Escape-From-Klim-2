namespace EFK2.Features.AI.Combat.Interfaces
{
	public interface IConfigurableAttackExecutor<TData> : IAttackExecutor
	{
		void Configure(TData data);
	}
}
