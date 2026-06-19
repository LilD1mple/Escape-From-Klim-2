using EFK2.Core.Extensions;
using EFK2.Features.Graphics.PostProcess;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Graphics
{
	public class PostProcessServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindPostProcessService();
		}

		private void BindPostProcessService()
		{
			Container.BindInterfacesAndSelfToSingleLazy<PostProcessService>();
		}
	}
}