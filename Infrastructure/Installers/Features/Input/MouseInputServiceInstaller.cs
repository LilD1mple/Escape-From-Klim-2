using EFK2.Core.Extensions;
using EFK2.Features.Player.Inputs.Mouse;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Input
{
	public class MouseInputServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindMouseInput();
		}

		private void BindMouseInput()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<MouseInputService>();
		}
	}
}