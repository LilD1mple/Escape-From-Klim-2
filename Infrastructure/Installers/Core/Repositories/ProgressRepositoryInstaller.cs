using EFK2.Core.Extensions;
using EFK2.Core.SaveLoad.Repositories;
using EFK2.Core.SaveLoad.Repositories.Interfaces;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core.Repositories
{
	public class ProgressRepositoryInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindProgressRepository();
		}

		private void BindProgressRepository()
		{
			Container.BindInterfaceImplementationSingleNonLazy<IProgressRepository, ProgressRepository>();
		}
	}
}
