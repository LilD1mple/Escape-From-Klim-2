using EFK2.Core.Extensions;
using EFK2.Core.SaveLoad.IO;
using UnityEngine;
using Zenject;

namespace EFK2.Infrastructure.Installers.Core
{
	public class SaveLoadServiceInstaller : MonoInstaller
	{
		[SerializeField] private ES3SerializableSettings _settings;

		public override void InstallBindings()
		{
			BindSaveLoad();
		}

		private void BindSaveLoad()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<EasySaveLoadService>(_settings);
		}
	}
}
