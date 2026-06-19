using EFK2.Core.Extensions;
using EFK2.Features.AI.Data.Builder;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.AI
{
	public class AIStateMachineBuilderInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindBuilder();
		}

		private void BindBuilder()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AIStateMachineBuilder>();
		}
	}
}
