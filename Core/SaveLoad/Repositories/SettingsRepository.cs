using EFK2.Core.SaveLoad.IO.Interfaces;
using EFK2.Core.SaveLoad.Repositories.Interfaces;
using EFK2.Features.Settings;
using System.Collections.Generic;
using Zenject;

namespace EFK2.Core.SaveLoad.Repositories
{
	public sealed class SettingsRepository : KeyValidatorRepository, ISettingsRepository
	{
		private const string SettingsFileName = "Settings.es3";

		[Inject]
		public SettingsRepository(ISecuredSaveLoadService saveLoadService) : base(saveLoadService) { }

		protected override HashSet<string> KnownKeys => new()
		{
			SettingsKeys.MasterAudioKey,
			SettingsKeys.MusicAudioKey,
			SettingsKeys.SoundsAudioKey,
			SettingsKeys.DebugKey,
			SettingsKeys.MouseSensivityKey,
			SettingsKeys.VSynsKey,
			SettingsKeys.QualityKey,
			SettingsKeys.AntiAliasingKey,
			SettingsKeys.FPSCounterKey,
			SettingsKeys.FullScreenKey,
			SettingsKeys.PostProcessKey,
			SettingsKeys.ScreenResolutionKey,
			SettingsKeys.TargetFramerateKey,
			SettingsKeys.FullScreenKey,
			SettingsKeys.LanguageKey,
			SettingsKeys.AttackKey,
			SettingsKeys.RunKey,
			SettingsKeys.ThrowKey,
			SettingsKeys.JumpKey,
			SettingsKeys.CrouchKey,
			SettingsKeys.PauseKey,
			SettingsKeys.InteractKey,
			SettingsKeys.LightningSpellAttackKey,
			SettingsKeys.TemporaryExplosionSpellAttackKey,
		};

		public T Load<T>(string key, T defaultValue)
		{
			return LoadInternal(key, defaultValue, SettingsFileName);
		}

		public void SaveSettings(IReadOnlyDictionary<string, object> settingsData)
		{
			foreach (var pair in settingsData)
			{
				SaveInternal(pair.Key, pair.Value, SettingsFileName);
			}
		}

		public void DeleteKeys(IReadOnlyCollection<string> keys)
		{
			foreach (var key in keys)
			{
				DeleteInternal(key, SettingsFileName);
			}
		}
	}
}
