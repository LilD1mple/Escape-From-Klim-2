using EFK2.Core.Extensions;
using EFK2.Features.Display.FPSCounter;
using EFK2.Features.Display.FPSCounter.Interfaces;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Display
{
	public class FPSCounterServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindFPSService();
		}

		private void BindFPSService()
		{
			Container.BindInterfaceImplementationSingleLazy<IFPSCounterService, FPSCounterService>();
		}
	}
}