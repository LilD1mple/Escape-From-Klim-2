using EFK2.Core.Extensions;
using EFK2.Features.Player.Healthing.Provider;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class PlayerDamageProviderInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindProvider();
		}

		private void BindProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<PlayerDamageProvider>();
		}
	}
}
