using System;

namespace EFK2.Features.Combat.Spells.Charger.Interfaces
{
	public interface ISpellChargeService
	{
		event Action<float> ChargePercentageChange;
		event Action<bool> CanCastChange;
		bool CanCast { get; }
		void Configure(float regenerationTime);
		void ConsumeCharge();
		void Tick(float deltaTime);
	}
}
