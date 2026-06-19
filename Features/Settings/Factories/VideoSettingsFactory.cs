using EFK2.Features.Display.FPSCounter.Interfaces;
using EFK2.Features.Display.FPSCounter.View.Interfaces;
using EFK2.Features.Display.ScreenService.Interfaces;
using EFK2.Features.Graphics.AntiAliasing.Interfaces;
using EFK2.Features.Graphics.PostProcess.Interfaces;
using EFK2.Features.Graphics.Quality.Interfaces;
using EFK2.Features.Settings.Interfaces;
using EFK2.Features.Settings.Models;
using System.Collections.Generic;
using Zenject;

namespace EFK2.Features.Settings.Factories
{
	public sealed class VideoSettingsFactory : ISettingModelFactory
	{
		private readonly IScreenService _screenService;
		private readonly IQualityService _qualityService;
		private readonly IPostProcessService _postProcessService;
		private readonly IFPSCounterService _fPSCounterService;
		private readonly IAntiAliasingService _aliasingService;
		private readonly IFPSCounterView _fPSCounterView;

		private const int AntiAliasingDefaultValue = 1;
		private const int QualityDefaultValue = 2;
		private const int ScreenResolutionDefaultValue = 1;
		private const int TargetFramerateDefaultValue = 0;

		private const bool FPSCounterDefaultValue = true;
		private const bool FullScreenDefaultValue = true;
		private const bool PostProcessDefaultValue = true;
		private const bool VSynsDefaultValue = true;

		[Inject]
		public VideoSettingsFactory(IScreenService screenService, IQualityService qualityService, IPostProcessService postProcessService, IFPSCounterService fPSCounterService, IAntiAliasingService aliasingService, IFPSCounterView fPSCounterView)
		{
			_screenService = screenService;
			_qualityService = qualityService;
			_postProcessService = postProcessService;
			_fPSCounterService = fPSCounterService;
			_aliasingService = aliasingService;
			_fPSCounterView = fPSCounterView;
		}

		public IEnumerable<ISettingModel> CreateModels()
		{
			yield return new AntiAliasingSettingModel(SettingsKeys.AntiAliasingKey, _aliasingService, AntiAliasingDefaultValue);
			yield return new FPSCounterSettingModel(SettingsKeys.FPSCounterKey, _fPSCounterView, FPSCounterDefaultValue);
			yield return new FullScreenSettingModel(SettingsKeys.FullScreenKey, _screenService, FullScreenDefaultValue);
			yield return new GraphicsQualitySettingModel(_qualityService, SettingsKeys.QualityKey, QualityDefaultValue);
			yield return new PostProcessingSettingModel(SettingsKeys.PostProcessKey, _postProcessService, PostProcessDefaultValue);
			yield return new ScreenResolutionSettingModel(SettingsKeys.ScreenResolutionKey, _screenService, ScreenResolutionDefaultValue);
			yield return new TargetFramerateSettingModel(SettingsKeys.TargetFramerateKey, _fPSCounterService, TargetFramerateDefaultValue);
			yield return new VSyncSettingModel(_qualityService, SettingsKeys.VSynsKey, VSynsDefaultValue);
		}
	}
}
