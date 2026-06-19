using EFK2.Core.Extensions;
using EFK2.Features.GameFlow.Pause;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.GameFlow
{
	public class PauseServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindPauseService();
		}

		private void BindPauseService()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<PauseService>();
		}
	}
}