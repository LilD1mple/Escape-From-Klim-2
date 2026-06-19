using EFK2.Core.Extensions;
using EFK2.Features.UI.Tips;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.UI
{
	public class TipServiceInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindTipService();
		}

		private void BindTipService()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<TipService>();
		}
	}
}
