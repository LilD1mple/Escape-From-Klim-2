using EFK2.Core.SaveLoad.Repositories.Interfaces;
using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EFK2.Features.Player.Inputs.Keyboard
{
	public sealed class KeyboardKeysLoader
	{
		private ISettingsRepository _settingsRepository;

		public void LoadKeys(IKeyboardUpdateService keyboardUpdateService, ISettingsRepository settingsRepository)
		{
			_settingsRepository = settingsRepository;

			LoadKeysFromStorage(keyboardUpdateService);
		}

		private void LoadKeysFromStorage(IKeyboardUpdateService keyboardUpdateService)
		{
			IReadOnlyDictionary<string, KeyCode> keyboardKeys = keyboardUpdateService.KeyValues.ToDictionary(x => x.Key, x => x.Value);

			IEnumerable<string> keys = keyboardKeys.Keys;

			foreach (var key in keys)
			{
				KeyCode oldKey = keyboardKeys[key];

				KeyCode newKey = _settingsRepository.Load(key, oldKey);

				keyboardUpdateService.SetKey(key, newKey);
			}
		}
	}
}
