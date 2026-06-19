using Cysharp.Threading.Tasks;
using EFK2.Core.Events;
using EFK2.Core.Events.Signals;
using EFK2.Features.Player.PlayerData.Readers;
using EFK2.Features.Player.PlayerData.Writers;
using EFK2.Features.Player.Stamina.Interfaces;
using System;
using UnityEngine;

namespace EFK2.Features.Player.Stamina
{
	public sealed class StaminaService : IStaminaService
	{
		private float _currentStaminaCount;

		private UniTask _currentRegenerationTask;

		private readonly float _staminaCost;
		private readonly float _regenerationConst;
		private readonly float _staminaDelayRegeneration;
		private readonly float _staminaCount;

		private readonly EventBus _eventBus;

		private readonly IStaminaWriter _staminaWriter;
		private readonly IRunKeyPressedReader _runKeyPressedReader;

		private const float MinStaminaCount = 0f;

		public StaminaService(EventBus eventBus, IStaminaWriter staminaWriter, IRunKeyPressedReader runKeyPressedReader, float staminaCount, float staminaCost, float regenerationConst, float staminaDelayRegeneration)
		{
			_staminaCost = staminaCost;
			_regenerationConst = regenerationConst;
			_staminaDelayRegeneration = staminaDelayRegeneration;
			_eventBus = eventBus;
			_staminaWriter = staminaWriter;
			_runKeyPressedReader = runKeyPressedReader;
			_staminaCount = staminaCount;
			_currentStaminaCount = _staminaCount;
			_staminaWriter.SetStaminaCount(_currentStaminaCount);
		}

		public void Consume()
		{
			_currentStaminaCount -= _staminaCost * Time.deltaTime;

			_currentStaminaCount = Mathf.Clamp(_currentStaminaCount, MinStaminaCount, _staminaCount);

			RaiseUpdateStaminaEvent();
		}

		public void Update()
		{
			if (_currentStaminaCount < _staminaCount
				&& _currentRegenerationTask.Status.IsCompleted()
				&& _runKeyPressedReader.IsRunKeyPressed == false)
			{
				_currentRegenerationTask = RegenerateStamina();
			}
		}

		private async UniTask RegenerateStamina()
		{
			_currentStaminaCount += _regenerationConst;

			if (_currentStaminaCount > _staminaCount)
				_currentStaminaCount = _staminaCount;

			RaiseUpdateStaminaEvent();

			await UniTask.Delay(TimeSpan.FromSeconds(_staminaDelayRegeneration));
		}

		private void RaiseUpdateStaminaEvent()
		{
			_staminaWriter.SetStaminaCount(_currentStaminaCount);

			_eventBus.Raise(new StaminaChangedSignal(_currentStaminaCount, _staminaCount));
		}
	}
}
