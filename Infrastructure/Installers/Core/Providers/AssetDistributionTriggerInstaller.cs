using EFK2.Core.Extensions;
using EFK2.Core.Providers.Asset.Distributor;
using UnityEngine.SceneManagement;
using Zenject;

namespace Assets.Scripts.Infrastructure.Installers.Core.Providers
{
	public class AssetDistributionTriggerInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindTrigger();
		}

		private void BindTrigger()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AssetDistributionTrigger>(SceneManager.GetActiveScene());
		}
	}
}
