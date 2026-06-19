using EFK2.Core.Extensions;
using EFK2.Features.Display.ScreenService;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Display
{
	public class ScreenServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindScreenService();
		}

		private void BindScreenService()
		{
			Container.BindInterfacesAndSelfToSingleLazy<ScreenService>();
		}
	}
}