using EFK2.Core.Extensions;
using EFK2.Features.Player.Container;
using EFK2.Features.Player.Healthing;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class PlayerContainerInstaller : MonoInstaller
	{
		[SerializeField] private Camera _playerCamera;
		[SerializeField] private Health _health;
		[SerializeField] private Transform _playerTransform;

		public override void InstallBindings()
		{
			BindTarget();
		}

		private void BindTarget()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<PlayerContainer>(_playerCamera, _health, _playerTransform);
		}
	}
}