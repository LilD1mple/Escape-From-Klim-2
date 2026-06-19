using EFK2.Features.Player.Buff.Data.Effects;

namespace EFK2.Features.Player.Buff.Stats
{
	public sealed class StatModifier<T>
	{
		public readonly T Value;
		public readonly ModifierType Type;

		public StatModifier(T value, ModifierType type)
		{
			Value = value;
			Type = type;
		}
	}
}
