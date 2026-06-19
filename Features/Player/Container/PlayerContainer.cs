using EFK2.Features.Player.Container.Interfaces;
using EFK2.Features.Player.Healthing;
using UnityEngine;

namespace EFK2.Features.Player.Container
{
	public sealed class PlayerContainer : IPlayerContainer
	{
		private readonly Camera _playerCamera;
		private readonly Health _health;

		private readonly Transform _playerTransform;

		public PlayerContainer(Camera playerCamera, Health health, Transform playerTransform)
		{
			_playerCamera = playerCamera;
			_health = health;
			_playerTransform = playerTransform;
		}

		public Camera PlayerCamera => _playerCamera;
		public Health Health => _health;
		public Transform Player => _playerTransform;
	}
}