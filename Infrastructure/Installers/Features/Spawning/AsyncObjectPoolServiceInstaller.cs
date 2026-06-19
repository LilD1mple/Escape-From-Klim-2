using EFK2.Core.Extensions;
using EFK2.Features.Spawning.Pooling;
using EFK2.Features.Spawning.Pooling.Providers;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Spawning
{
	public class AsyncObjectPoolServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindPoolPresetProvider();

			BindObjectPool();
		}

		private void BindPoolPresetProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AddressablePoolPresetProvider>();
		}

		private void BindObjectPool()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<ObjectPoolService>();
		}
	}
}
