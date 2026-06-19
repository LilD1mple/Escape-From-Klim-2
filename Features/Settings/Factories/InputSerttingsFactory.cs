using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using EFK2.Features.Player.Inputs.Mouse.Interfaces;
using EFK2.Features.Settings.Interfaces;
using EFK2.Features.Settings.Models;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Settings.Factories
{
	public sealed class InputSerttingsFactory : ISettingModelFactory
	{
		private readonly IMouseInputService _mouseInputService;
		private readonly IKeyboardUpdateService _keyboardUpdateService;

		private const float MouseSensivityDefaultValue = 3f;

		[Inject]
		public InputSerttingsFactory(IMouseInputService mouseInputService, IKeyboardUpdateService keyboardUpdateService)
		{
			_mouseInputService = mouseInputService;
			_keyboardUpdateService = keyboardUpdateService;
		}

		public IEnumerable<ISettingModel> CreateModels()
		{
			yield return new MouseSensitivitySettingModel(SettingsKeys.MouseSensivityKey, _mouseInputService.MouseSensitivityService, MouseSensivityDefaultValue);

			yield return new RebindableKeySettingModel(SettingsKeys.JumpKey, _keyboardUpdateService, KeyCode.Space);
			yield return new RebindableKeySettingModel(SettingsKeys.RunKey, _keyboardUpdateService, KeyCode.LeftShift);
			yield return new RebindableKeySettingModel(SettingsKeys.InteractKey, _keyboardUpdateService, KeyCode.E);
			yield return new RebindableKeySettingModel(SettingsKeys.CrouchKey, _keyboardUpdateService, KeyCode.LeftControl);
			yield return new RebindableKeySettingModel(SettingsKeys.ThrowKey, _keyboardUpdateService, KeyCode.Tab);
			yield return new RebindableKeySettingModel(SettingsKeys.AttackKey, _keyboardUpdateService, KeyCode.Mouse0);
			yield return new RebindableKeySettingModel(SettingsKeys.LightningSpellAttackKey, _keyboardUpdateService, KeyCode.R);
			yield return new RebindableKeySettingModel(SettingsKeys.TemporaryExplosionSpellAttackKey, _keyboardUpdateService, KeyCode.T);
			yield return new RebindableKeySettingModel(SettingsKeys.PauseKey, _keyboardUpdateService, KeyCode.Escape);
		}
	}
}
