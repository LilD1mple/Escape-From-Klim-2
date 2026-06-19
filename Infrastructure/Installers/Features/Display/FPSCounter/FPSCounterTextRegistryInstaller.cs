using EFK2.Core.Extensions;
using EFK2.Features.Display.FPSCounter.View;
using TMPro;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Display
{
	public class FPSCounterTextRegistryInstaller : MonoInstaller
	{
		[SerializeField] private TMP_Text _fpsCounterText;

		public override void InstallBindings()
		{
			BindCounterRegistry();
		}

		private void BindCounterRegistry()
		{
			Container.BindInterfacesAndSelfToSingleLazyWithArguments<FPSCounerTextRegistry>(_fpsCounterText);
		}
	}
}
