using EFK2.Core.Extensions;
using EFK2.Features.Graphics.AntiAliasing;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Graphics
{
	public class AntiAliasingServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindService();
		}

		private void BindService()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AntiAliasingService>();
		}
	}
}
