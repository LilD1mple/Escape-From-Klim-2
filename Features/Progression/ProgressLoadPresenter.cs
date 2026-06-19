using Cysharp.Threading.Tasks;
using EFK2.Core.Localization.Interfaces;
using EFK2.Features.Audio.Interfaces;
using EFK2.Features.GameFlow.GameBootstrap.Interfaces;
using EFK2.Features.Progression.Factory.Interfaces;
using EFK2.Features.Progression.Provider.Interfaces;
using EFK2.Features.UI.ModalDialog.Interfaces;
using EFK2.Features.UI.ModalDialog.Requests;
using System;
using System.Collections.Generic;
using Zenject;

namespace EFK2.Features.Progression
{
	public sealed class ProgressLoadPresenter : IInitializable, IDisposable
	{
		private readonly List<SavedProgressRow> _loadedRows = new();

		private readonly ProgressLoadView _view;

		private readonly IProgressSpriteLoader _progressSpriteLoader;
		private readonly IProgressSpriteReleaser _progressSpriteReleaser;

		private readonly IProgressService _progressService;
		private readonly IGameBootstrapper _gameBootstrapper;
		private readonly ILocalizationService _localizationService;
		private readonly IDialogService _dialogService;
		private readonly IMusicService _musicService;

		private readonly ISavedProgressRowCreator _savedProgressRowCreator;
		private readonly ISavedProgressRowReleaser _savedProgressRowReleaser;

		private const string Title = "DeleteDialogTitle";
		private const string Message = "DeleteDialogMessage";
		private const string ConfirmButtonText = "DeleteDialogConfirm";
		private const string RejectButtonText = "DeleteDialogReject";

		private const string SaveText = "SavedProgressText";
		private const string SaveDifficultText = "SavedDifficultText";

		private const float MusicFadeDuration = 2f;

		[Inject]
		public ProgressLoadPresenter(
			IDialogService dialogService, IProgressService progressService, IGameBootstrapper gameBootstrapper,
			IProgressSpriteLoader progressSpriteLoader, IProgressSpriteReleaser progressSpriteReleaser,
			ILocalizationService localizationService, IMusicService musicService,
			ISavedProgressRowCreator savedProgressRowCreator, ISavedProgressRowReleaser savedProgressRowReleaser,
			ProgressLoadView view)
		{
			_view = view;
			_dialogService = dialogService;
			_progressService = progressService;
			_gameBootstrapper = gameBootstrapper;
			_progressSpriteLoader = progressSpriteLoader;
			_progressSpriteReleaser = progressSpriteReleaser;
			_localizationService = localizationService;
			_musicService = musicService;
			_savedProgressRowCreator = savedProgressRowCreator;
			_savedProgressRowReleaser = savedProgressRowReleaser;
		}

		public void Initialize()
		{
			_view.LoadRequest += OnProgressLoadRequested;
			_view.DeleteRequest += OnProgressDeleteRequested;
			_view.CloseRequest += OnCloseWindowRequested;
		}

		public void Dispose()
		{
			_view.LoadRequest -= OnProgressLoadRequested;
			_view.DeleteRequest -= OnProgressDeleteRequested;
			_view.CloseRequest -= OnCloseWindowRequested;

			ClearView();
		}

		public void RefreshView()
		{
			RefreshViewAsync().Forget();
		}

		private void OnProgressLoadRequested(ProgressData data)
		{
			_musicService.ResetMusic(MusicFadeDuration);

			_gameBootstrapper.BootstrapFromSave(data);
		}

		private void OnProgressDeleteRequested(ProgressData data)
		{
			string title = GetLocalizedValue(Title);
			string decription = GetLocalizedValue(Message);
			string confirmButtonText = GetLocalizedValue(ConfirmButtonText);
			string rejectButtonText = GetLocalizedValue(RejectButtonText);

			var request = new ConfirmationRequest
			(
				title,
				decription,
				new List<DialogAction>()
				{
					new DialogAction(rejectButtonText, null),
					new DialogAction(confirmButtonText, () => RemoveProgressRow(data))
				}
			);

			_dialogService.Request(request);
		}

		private void OnCloseWindowRequested()
		{
			ClearView();
		}

		private string GetLocalizedValue(string key)
		{
			return _localizationService.GetLocalizedValue(key);
		}

		private void RemoveProgressRow(ProgressData data)
		{
			_progressService.RemoveProgress(data);

			RefreshViewAsync().Forget();
		}

		private void ClearView()
		{
			for (int i = 0; i < _loadedRows.Count; i++)
			{
				_savedProgressRowReleaser.Release(_loadedRows[i]);
			}

			_progressSpriteReleaser.ReleaseAllSprites();

			_loadedRows.Clear();
			_view.Clear();
		}

		private async UniTaskVoid RefreshViewAsync()
		{
			_view.Clear();

			var progresses = _progressService.GetProgresses();

			if (progresses.Count == 0)
			{
				_view.ShowProgressNotFound();
				return;
			}

			foreach (var progressData in progresses)
			{
				var sprite = await _progressSpriteLoader.LoadSpriteAsync(progressData.ProgressSpriteKey);

				var row = await _savedProgressRowCreator.CreateAsync(_view.Content, new RowArguments(progressData, GetLocalizedValue(progressData.Progress), GetLocalizedValue(SaveText), GetLocalizedValue(SaveDifficultText), sprite));

				_view.RegisterRow(row);

				_loadedRows.Add(row);
			}

			_view.ShowProgressLoaded();
		}
	}
}