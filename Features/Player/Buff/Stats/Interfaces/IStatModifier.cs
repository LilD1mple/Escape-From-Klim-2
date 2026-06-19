namespace EFK2.Features.Player.Buff.Stats
{
	public interface IStatModifier<T>
	{
		void AddModifier(StatModifier<T> modifier);
		void RemoveModifier(StatModifier<T> modifier);
	}
}
