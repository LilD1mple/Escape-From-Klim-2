using EFK2.Core.Extensions;
using EFK2.Core.Initialization;
using EFK2.Core.Initialization.Interfaces;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core
{
	public class SceneInitializerInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindSceneInitializer();
		}

		private void BindSceneInitializer()
		{
			Container.BindInterfaceImplementationSingleLazy<ISceneInitializer, SceneInitializer>();
		}
	}
}
