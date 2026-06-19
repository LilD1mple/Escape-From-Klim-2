using EFK2.Core.Extensions;
using EFK2.Core.Instantiate;
using Zenject;
using SceneContextRegistry = EFK2.Core.Instantiate.Registry.SceneContextRegistry;

namespace EFK2.Infrastructure.Installers.Core
{
	public class AssetInstantiatorInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindContextRegistry();

			BindAssetInstantiator();
		}

		private void BindContextRegistry()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<SceneContextRegistry>();
		}

		private void BindAssetInstantiator()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AddressableAssetInstantiator>();
		}
	}
}
