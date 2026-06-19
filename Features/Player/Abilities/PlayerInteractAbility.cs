using EFK2.Features.Player.Interact;
using EFK2.Features.Player.PlayerData.Readers;

namespace EFK2.Features.Player.Abilities
{
	public sealed class PlayerInteractAbility : IPlayerAbility
	{
		private readonly bool _raycastEnabled;

		private readonly IRaycastService _raycastService;
		private readonly IInteractKeyPressedReader _interactKeyPressedReader;

		public PlayerInteractAbility(IRaycastService raycastService, IInteractKeyPressedReader interactKeyPressedReader, bool raycastEnabled)
		{
			_raycastService = raycastService;
			_interactKeyPressedReader = interactKeyPressedReader;
			_raycastEnabled = raycastEnabled;
		}

		public void Execute(float deltaTime)
		{
			HandleRaycast();
		}

		private void HandleRaycast()
		{
			if (_raycastEnabled && _interactKeyPressedReader.IsInteractKeyPressed)
				_raycastService.Raycast();
		}
	}
}
