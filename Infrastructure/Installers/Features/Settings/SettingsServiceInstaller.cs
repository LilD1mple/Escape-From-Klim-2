using EFK2.Core.Extensions;
using EFK2.Features.Settings;
using EFK2.Features.Settings.Factories;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Settings
{
	public class SettingsServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindFactories();

			BindService();

			BindRegister();
		}

		private void BindRegister()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<SettingsRegister>();
		}

		private void BindService()
		{
			Container.BindInterfacesAndSelfToSingleLazy<SettingsService>();
		}

		private void BindFactories()
		{
			Container.BindInterfaceImplementationTransientLazy<ISettingModelFactory, AudioSettingsFactory>();
			Container.BindInterfaceImplementationTransientLazy<ISettingModelFactory, InputSerttingsFactory>();
			Container.BindInterfaceImplementationTransientLazy<ISettingModelFactory, VideoSettingsFactory>();
			Container.BindInterfaceImplementationTransientLazy<ISettingModelFactory, GameSettingsFactory>();
		}
	}
}