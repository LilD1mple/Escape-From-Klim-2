using EFK2.Core.Extensions;
using EFK2.Features.Graphics.Quality;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Graphics
{
	public class QualityServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindQualityService();
		}

		private void BindQualityService()
		{
			Container.BindInterfacesAndSelfToSingleLazy<QualityService>();
		}
	}
}
