using EFK2.Core.Extensions;
using EFK2.Core.Initialization;
using UnityEngine.SceneManagement;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core
{
	public class SceneInitializationTriggerInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindTrigger();
		}

		private void BindTrigger()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<SceneInitializationTrigger>(SceneManager.GetActiveScene());
		}
	}
}
