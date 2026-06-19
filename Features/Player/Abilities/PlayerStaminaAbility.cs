using EFK2.Features.Player.PlayerData.Readers;
using EFK2.Features.Player.Stamina.Interfaces;

namespace EFK2.Features.Player.Abilities
{
	public sealed class PlayerStaminaAbility : IPlayerAbility
	{
		private readonly bool _staminaEnabled;

		private readonly IPlayerRunReader _playerRunReader;
		private readonly IRunKeyPressedReader _runKeyPressedReader;

		private readonly IStaminaService _staminaService;

		public PlayerStaminaAbility(IStaminaService staminaService, IPlayerRunReader playerRunReader, IRunKeyPressedReader runKeyPressedReader,
							  bool staminaEnabled)
		{
			_staminaService = staminaService;
			_playerRunReader = playerRunReader;
			_runKeyPressedReader = runKeyPressedReader;
			_staminaEnabled = staminaEnabled;
		}

		public void Execute(float deltaTime)
		{
			if (_staminaEnabled == false)
				return;

			ConsumeStamina();

			UpdateStamina();
		}

		private void UpdateStamina()
		{
			_staminaService.Update();
		}

		private void ConsumeStamina()
		{
			if (_staminaEnabled == false || _runKeyPressedReader.IsRunKeyPressed == false || _playerRunReader.CanPlayerRun == false)
				return;

			_staminaService.Consume();
		}
	}
}
