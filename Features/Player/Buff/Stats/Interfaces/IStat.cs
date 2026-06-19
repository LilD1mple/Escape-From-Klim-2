namespace EFK2.Features.Player.Buff.Stats.Interfaces
{
	public interface IStat<T>
	{
		T BaseValue { get; }
		T Value { get; }
		void AddModifier(StatModifier<T> modifier);
		void RemoveModifier(StatModifier<T> modifier);
	}
}
