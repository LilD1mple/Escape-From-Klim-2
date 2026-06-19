using EFK2.Core.Extensions;
using EFK2.Tools.Debugging.Logger;
using EFK2.Tools.Debugging.Logger.Writer;
using EFK2.Tools.Debugging.Logger.Writer.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Tools
{
	public class DebugLoggerInstaller : MonoInstaller
	{
		public override void InstallBindings()
		{
			BindLogWriters();

			BindLogger();
		}

		private void BindLogWriters()
		{
			var fileWriter = new FileDebugWriter(Application.dataPath + "/Logs");

			Container.BindInterfacesAndSelfToSingleNonLazyFromInstance<ILogWriter>(fileWriter);
		}

		private void BindLogger()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<DebugLogger>();
		}
	}
}