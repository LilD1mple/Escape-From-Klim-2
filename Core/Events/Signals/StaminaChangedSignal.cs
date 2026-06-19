using EFK2.Core.Events.Interfaces;

namespace EFK2.Core.Events.Signals
{
	public readonly struct StaminaChangedSignal : IEvent
	{
		public StaminaChangedSignal(float currentStamina, float maxStamina)
		{
			CurrentStamina = currentStamina;

			MaxStamina = maxStamina;
		}

		public float CurrentStamina { get; }
		public float MaxStamina { get; }
	}
}
