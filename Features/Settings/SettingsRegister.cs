using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Late.Interfaces;
using EFK2.Features.Settings.Factories;
using EFK2.Features.Settings.Interfaces;
using System.Collections.Generic;
using Zenject;

namespace EFK2.Features.Settings
{
	public sealed class SettingsRegister : ILateInitializable
	{
		private UniTaskCompletionSource _completionSource;

		private readonly List<ISettingModelFactory> _factories;
		private readonly IRegisterSettingModelService _registerSettingModelService;

		[Inject]
		public SettingsRegister(IRegisterSettingModelService registerSettingModelService, List<ISettingModelFactory> factories)
		{
			_registerSettingModelService = registerSettingModelService;
			_factories = factories;
		}

		public UniTask InitializationTask => _completionSource.Task;

		public void Initialize()
		{
			LoadSettings();
		}

		private void LoadSettings()
		{
			_completionSource = new UniTaskCompletionSource();

			for (int i = 0; i < _factories.Count; i++)
			{
				ISettingModelFactory factory = _factories[i];

				foreach (var model in factory.CreateModels())
				{
					_registerSettingModelService.RegisterModel(model);
				}
			}

			_completionSource.TrySetResult();
		}
	}
}
