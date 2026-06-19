using EFK2.Core.Extensions;
using EFK2.Features.GameFlow.Pause;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.GameFlow
{
	public class PauseMenuBuilderInstaller : MonoInstaller
	{
		[SerializeField] private AssetReferenceGameObject _pauseMenuReference;

		public override void InstallBindings()
		{
			BindPauseBuilder();
		}

		private void BindPauseBuilder()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<PauseMenuBuilder>(_pauseMenuReference);
		}
	}
}
