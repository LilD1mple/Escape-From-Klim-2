using EFK2.Core.Extensions;
using EFK2.Features.Player.Inventory.View;
using EFK2.Features.Player.Inventory.View.Factory;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Player
{
	public class InteractableItemViewServiceInstaller : MonoInstaller
	{
		[SerializeField] private AssetReferenceGameObject _viewReference;
		[SerializeField] private Canvas _renderCanvas;

		public override void InstallBindings()
		{
			BindFactory();

			BindInteractableUIService();
		}

		private void BindFactory()
		{
			Container.BindInterfacesAndSelfToSingleLazy<InteractableItemViewFactory>();
		}

		private void BindInteractableUIService()
		{
			Container.BindInterfacesAndSelfToSingleLazyWithArguments<InteractableItemViewService>(_viewReference, _renderCanvas);
		}
	}
}
