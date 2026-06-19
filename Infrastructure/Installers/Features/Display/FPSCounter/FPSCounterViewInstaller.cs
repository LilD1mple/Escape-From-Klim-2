using EFK2.Core.Extensions;
using EFK2.Features.Display.FPSCounter.View;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Display
{
	public class FPSCounterViewInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindCounterView();
		}

		private void BindCounterView()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<FPSCounterView>();
		}
	}
}
