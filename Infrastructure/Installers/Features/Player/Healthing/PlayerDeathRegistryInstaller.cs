using EFK2.Core.Extensions;
using EFK2.Features.Player.Healthing;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class PlayerDeathRegistryInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindRegistry();
		}

		private void BindRegistry()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<PlayerDeathRegistry>();
		}
	}
}
