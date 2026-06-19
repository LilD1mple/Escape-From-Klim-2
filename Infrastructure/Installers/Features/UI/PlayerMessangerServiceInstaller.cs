using EFK2.Core.Extensions;
using EFK2.Features.UI.HUD;
using EFK2.Features.UI.HUD.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.UI
{
	public class PlayerMessangerServiceInstaller : MonoInstaller
	{
		[SerializeField] private PlayerMessangerService _playerMessanger;

		public override void InstallBindings()
		{
			BindTextAnimator();
		}

		private void BindTextAnimator()
		{
			Container.BindInterfaceImplementationSingleLazyFromInstance<IPlayerMessangerService, PlayerMessangerService>(_playerMessanger);
		}
	}
}