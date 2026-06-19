using EFK2.Core.Extensions;
using EFK2.Features.Player.Provider.Configuration;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class PlayerConfigurationProviderInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindConfigurationProvider();
		}

		private void BindConfigurationProvider()
		{
			Container.BindInterfacesAndSelfToSingleLazy<AddressablePlayerConfigurationProvider>();
		}
	}
}
