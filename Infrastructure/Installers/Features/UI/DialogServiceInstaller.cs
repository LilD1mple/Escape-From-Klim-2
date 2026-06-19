using EFK2.Core.Extensions;
using EFK2.Features.UI.ModalDialog;
using EFK2.Features.UI.ModalDialog.View.Decorator.Factory;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.UI
{
	public class DialogServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindMessageDialogService();
		}

		private void BindMessageDialogService()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<DialogService>(new DialogDecoratorFactory());
		}
	}
}
