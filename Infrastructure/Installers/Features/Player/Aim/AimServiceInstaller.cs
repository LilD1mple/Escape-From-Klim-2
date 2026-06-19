using EFK2.Core.Extensions;
using EFK2.Features.Player.Aim;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class AimServiceInstaller : MonoInstaller
	{
		[SerializeField] private AimPresenter _aimPresenter;

		public override void InstallBindings()
		{
			BindAimService();
		}

		private void BindAimService()
		{
			Container.BindInterfaceImplementationSingleLazyFromInstance<IAimService, AimPresenter>(_aimPresenter);
		}
	}
}