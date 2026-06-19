using EFK2.Features.Player.Buff.Data.Effects;
using EFK2.Features.Player.Buff.Stats.Interfaces;
using System;
using System.Collections.Generic;
using ZLinq;

namespace EFK2.Features.Player.Buff.Stats
{
	public sealed class Stat<T> : IStat<T>
	{
		private readonly List<StatModifier<T>> _modifiers = new();

		public event Action<T> OnValueChanged;

		public Stat(T baseValue)
		{
			BaseValue = baseValue;
			RecalculateValue();
		}

		public T BaseValue { get; private set; }
		public T Value { get; private set; }

		public void AddModifier(StatModifier<T> modifier)
		{
			_modifiers.Add(modifier);
			RecalculateValue();
		}

		public void RemoveModifier(StatModifier<T> modifier)
		{
			var modToRemove = _modifiers.AsValueEnumerable().FirstOrDefault(m => m.Value.Equals(modifier.Value) && m.Type == modifier.Type);

			if (modToRemove != null)
			{
				_modifiers.Remove(modToRemove);
				RecalculateValue();
			}
		}

		private void RecalculateValue()
		{
			if (typeof(T) == typeof(float))
			{
				float finalValue = Convert.ToSingle(BaseValue);

				foreach (var mod in _modifiers.AsValueEnumerable().Where(m => m.Type == ModifierType.Additive))
				{
					finalValue += Convert.ToSingle(mod.Value);
				}

				foreach (var mod in _modifiers.AsValueEnumerable().Where(m => m.Type == ModifierType.Multiplicative))
				{
					finalValue *= Convert.ToSingle(mod.Value);
				}

				Value = (T)Convert.ChangeType(finalValue, typeof(T));
			}
			else
			{
				Value = BaseValue;
			}

			OnValueChanged?.Invoke(Value);
		}
	}
}
