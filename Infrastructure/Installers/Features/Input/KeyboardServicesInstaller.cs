using EFK2.Core.Extensions;
using EFK2.Features.Player.Inputs.Keyboard;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Input
{
	public class KeyboardServicesInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindKeyboardInput();
		}

		private void BindKeyboardInput()
		{
			Container.BindInterfacesAndSelfToSingleLazy<KeyboardInputService>();
		}
	}
}