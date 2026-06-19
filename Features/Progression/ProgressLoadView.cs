using EFK2.Core.Localization.Interfaces;
using EFK2.Features.UI.ModalDialog.Interfaces;
using EFK2.Features.UI.ModalDialog.Requests;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zenject;

namespace EFK2.Features.Progression
{
	public sealed class ProgressLoadView : IInitializable, IDisposable
	{
		private readonly Button _progressWindowCloseButton;
		private readonly Transform _content;

		private readonly UnityEvent _progressLoadCallback;

		private readonly List<SavedProgressRow> _spawnedRows = new();

		private readonly IDialogService _dialogService;
		private readonly ILocalizationService _localizationService;

		private const string Title = "ProgressNotFoundDialogTitle";
		private const string Message = "ProgressNotFoundDialogMessage";

		[Inject]
		public ProgressLoadView(
			IDialogService dialogService, ILocalizationService localizationService, Button progressWindowCloseButton,
			Transform content, UnityEvent progressLoadCallback)
		{
			_dialogService = dialogService;
			_localizationService = localizationService;
			_progressWindowCloseButton = progressWindowCloseButton;
			_content = content;
			_progressLoadCallback = progressLoadCallback;
		}

		public event Action<ProgressData> LoadRequest;
		public event Action<ProgressData> DeleteRequest;
		public event Action CloseRequest;

		public Transform Content => _content;

		public void Initialize()
		{
			_progressWindowCloseButton.onClick.AddListener(OnCloseButtonClicked);
		}

		public void Dispose()
		{
			_progressWindowCloseButton.onClick.RemoveListener(OnCloseButtonClicked);
		}

		public void RegisterRow(SavedProgressRow row)
		{
			row.LoadRequest += data => LoadRequest?.Invoke(data);
			row.DeleteRequest += data => DeleteRequest?.Invoke(data);
			_spawnedRows.Add(row);
		}

		public void ShowProgressNotFound()
		{
			_dialogService.Request(new MessageRequest(_localizationService.GetLocalizedValue(Title), _localizationService.GetLocalizedValue(Message)));
		}

		public void ShowProgressLoaded()
		{
			_progressLoadCallback?.Invoke();
		}

		public void Clear()
		{
			_spawnedRows.Clear();
		}

		private void OnCloseButtonClicked()
		{
			CloseRequest?.Invoke();
		}
	}
}
