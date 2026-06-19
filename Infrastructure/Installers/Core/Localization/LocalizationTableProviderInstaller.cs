using EFK2.Core.Extensions;
using EFK2.Core.Localization.Provider;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core
{
	public class LocalizationTableProviderInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindLocalizationProvider();
		}

		private void BindLocalizationProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AddressableLocalizationTableProvider>();
		}
	}
}
