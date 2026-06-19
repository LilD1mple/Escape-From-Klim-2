using EFK2.Core.Extensions;
using EFK2.Features.GameFlow.Start;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.GameFlow
{
	public class StartableServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindStartableService();
		}

		private void BindStartableService()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<StartableService>();
		}
	}
}