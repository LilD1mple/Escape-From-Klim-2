using EFK2.Core.Extensions;
using EFK2.Features.Progression;
using EFK2.Features.Progression.Interfaces;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Progression
{
	public class ProgressServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindProgressDataFactory();

			BindProgressService();
		}

		private void BindProgressDataFactory()
		{
			Container.BindInterfaceImplementationSingleLazy<IProgressDataFactory, ProgressDataFactory>();
		}

		private void BindProgressService()
		{
			Container.BindInterfaceImplementationSingleLazy<IProgressService, ProgressService>();
		}
	}
}