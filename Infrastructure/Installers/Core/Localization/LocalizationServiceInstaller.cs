using EFK2.Core.Extensions;
using EFK2.Core.Localization;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core
{
	public class LocalizationServiceInstaller : MonoInstaller
	{
		[SerializeField] private LocalizationDefinition _localizationDefinition;

		public override void InstallBindings()
		{
			BindLocalizationService();
		}

		private void BindLocalizationService()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<LocalizationService>(_localizationDefinition);
		}
	}
}
