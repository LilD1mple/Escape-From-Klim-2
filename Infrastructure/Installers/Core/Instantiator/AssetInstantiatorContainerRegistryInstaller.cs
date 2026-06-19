using EFK2.Core.Extensions;
using EFK2.Core.Instantiate.Registry;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core
{
	public class AssetInstantiatorContainerRegistryInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindContainerRegistry();
		}

		private void BindContainerRegistry()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<ContainerRegister>();
		}
	}
}
