using EFK2.Core.Extensions;
using EFK2.Core.SaveLoad.Repositories;
using EFK2.Core.SaveLoad.Repositories.Interfaces;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core.Repositories
{
	public class SettingsRepositoryInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindSettingsRepository();
		}

		private void BindSettingsRepository()
		{
			Container.BindInterfaceImplementationSingleNonLazy<ISettingsRepository, SettingsRepository>();
		}
	}
}
