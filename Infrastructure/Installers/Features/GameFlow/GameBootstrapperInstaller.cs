using EFK2.Core.Extensions;
using EFK2.Features.GameFlow.GameBootstrap;
using EFK2.Features.GameFlow.GameBootstrap.Interfaces;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.GameFlow
{
	public class GameBootstrapperInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindGameBootstrapper();
		}

		private void BindGameBootstrapper()
		{
			Container.BindInterfaceImplementationSingleNonLazy<IGameBootstrapper, GameBootstrapper>();
		}
	}
}
