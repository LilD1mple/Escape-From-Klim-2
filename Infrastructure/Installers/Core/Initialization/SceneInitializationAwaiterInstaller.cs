using EFK2.Core.Extensions;
using EFK2.Core.Initialization.Awaiter;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core
{
	public class SceneInitializationAwaiterInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindInitializationAwaiter();
		}

		private void BindInitializationAwaiter()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<SceneInitializationAwaiter>();
		}
	}
}
