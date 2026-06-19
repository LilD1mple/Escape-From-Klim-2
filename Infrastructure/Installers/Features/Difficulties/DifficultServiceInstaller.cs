using EFK2.Core.Extensions;
using EFK2.Features.Difficulties;
using EFK2.Features.Difficulties.Interfaces;
using EFK2.Features.Difficulties.Provider;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Dirfficulties
{
	public class DifficultServiceInstaller : MonoInstaller
	{
		[SerializeField] private List<DifficultReferencesMapping> _difficultReferencesMappings;

		public override void InstallBindings()
		{
			BindDifficultProvider();

			BindDifficultService();
		}

		private void BindDifficultProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<AddressableDifficultConfigurationProvider>(_difficultReferencesMappings);
		}

		private void BindDifficultService()
		{
			Container.BindInterfaceImplementationSingleLazy<IDifficultService, GameDifficultService>();
		}
	}
}