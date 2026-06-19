using EFK2.Features.Combat.Spells.Charger.Interfaces;
using System;
using UnityEngine;

namespace EFK2.Features.Combat.Spells.Charger
{
	public sealed class SpellChargeService : ISpellChargeService
	{
		private float _regenerationTime = 1f;
		private float _timeComplete = 0f;

		public event Action<float> ChargePercentageChange;
		public event Action<bool> CanCastChange;

		public bool CanCast { get; private set; } = false;

		public void Configure(float regenerationTime)
		{
			_regenerationTime = regenerationTime;
			_timeComplete = 0f;
			SetCanCast(false);
		}

		public void ConsumeCharge()
		{
			if (CanCast == false)
				return;

			_timeComplete = 0f;
			SetCanCast(false);
		}

		public void Tick(float deltaTime)
		{
			if (CanCast)
				return;

			_timeComplete += deltaTime;
			ChargePercentageChange?.Invoke(Mathf.InverseLerp(0f, _regenerationTime, _timeComplete));

			if (_timeComplete >= _regenerationTime)
			{
				SetCanCast(true);
			}
		}

		private void SetCanCast(bool canCast)
		{
			if (CanCast == canCast)
				return;

			CanCast = canCast;
			CanCastChange?.Invoke(CanCast);
		}
	}
}
