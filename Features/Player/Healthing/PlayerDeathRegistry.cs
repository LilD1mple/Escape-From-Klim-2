using EFK2.Core.Events;
using EFK2.Core.Events.Signals;
using EFK2.Features.Player.Container.Interfaces;
using System;
using Zenject;

namespace EFK2.Features.Player.Healthing
{
	public sealed class PlayerDeathRegistry : IInitializable, IDisposable
	{
		private readonly Health _playerHealth;
		private readonly EventBus _eventBus;

		[Inject]
		public PlayerDeathRegistry(IPlayerContainer playerContainer, EventBus eventBus)
		{
			_eventBus = eventBus;
			_playerHealth = playerContainer.Health;
		}

		public void Initialize() => _playerHealth.Died += OnPlayerKilled;
		public void Dispose() => _playerHealth.Died -= OnPlayerKilled;

		private void OnPlayerKilled() => _eventBus.Raise(new PlayerDiedSignal());
	}
}