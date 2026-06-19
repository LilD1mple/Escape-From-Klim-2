using EFK2.Core.Extensions;
using EFK2.Features.Spawning.Provider;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Spawning
{
	public class AttackWaveProviderInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindWaveProvider();
		}

		private void BindWaveProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AddressableAttackWaveProvider>();
		}
	}
}
