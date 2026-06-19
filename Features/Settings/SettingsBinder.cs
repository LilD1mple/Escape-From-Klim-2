using EFK2.Features.Settings.Interfaces;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;
using ZLinq;

namespace EFK2.Features.Settings
{
	public class SettingsBinder : MonoBehaviour
	{
		private ISettingsService _settingsService;

		private readonly List<ISettingPresenter> _boundPresenters = new();

		private void OnEnable()
		{
			InitializeAndBind();
		}

		private void OnDisable()
		{
			UnbindAllPresenters();
		}

		[Inject]
		public void Construct(ISettingsService settingsService)
		{
			_settingsService = settingsService;
		}

		private void InitializeAndBind()
		{
			var models = _settingsService.GetAllSettings().ToDictionary(m => m.Key);
			var presenters = FindObjectsOfType<MonoBehaviour>(true)
				.AsValueEnumerable()
				.OfType<ISettingPresenter>();

			foreach (var presenter in presenters)
			{
				if (models.TryGetValue(presenter.SettingKey, out var model))
				{
					bool wasBound = BindPresenterToModel(presenter, model);

					if (wasBound)
					{
						_boundPresenters.Add(presenter);
					}
				}
				else
				{
					Debug.LogWarning($"[{nameof(SettingsBinder)}] Не найдена модель для презентера с ключом '{presenter.SettingKey}'.");
				}
			}
		}

		private bool BindPresenterToModel(ISettingPresenter presenter, ISettingModel model)
		{
			if (presenter is ISettingPresenter<float> floatPresenter && model is ISettingModel<float> floatModel)
			{
				floatPresenter.Bind(floatModel);
				return true;
			}
			if (presenter is ISettingPresenter<int> intPresenter && model is ISettingModel<int> intModel)
			{
				intPresenter.Bind(intModel);
				return true;
			}
			if (presenter is ISettingPresenter<bool> boolPresenter && model is ISettingModel<bool> boolModel)
			{
				boolPresenter.Bind(boolModel);
				return true;
			}
			if (presenter is ISettingPresenter<KeyCode> keyCodePresenter && model is ISettingModel<KeyCode> keyCodeModel)
			{
				keyCodePresenter.Bind(keyCodeModel);
				return true;
			}

			return false;
		}

		private void UnbindAllPresenters()
		{
			for (int i = 0; i < _boundPresenters.Count; i++)
			{
				ISettingPresenter presenter = _boundPresenters[i];
				if (presenter is ISettingPresenter<float> pFloat) pFloat.Unbind();
				else if (presenter is ISettingPresenter<int> pInt) pInt.Unbind();
				else if (presenter is ISettingPresenter<bool> pBool) pBool.Unbind();
				else if (presenter is ISettingPresenter<KeyCode> pKeyCode) pKeyCode.Unbind();
			}

			_boundPresenters.Clear();
		}
	}
}
