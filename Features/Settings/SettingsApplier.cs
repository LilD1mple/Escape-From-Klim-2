using EFK2.Features.Settings.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Settings
{
	public class SettingsApplier : MonoBehaviour
	{
		private ISettingsService _settingsService;

		[Inject]
		public void Construct(ISettingsService settingsService)
		{
			_settingsService = settingsService;
		}

		public void ApplyAllChanges()
		{
			_settingsService.ApplyAllChangedSettings();
		}
	}
}
