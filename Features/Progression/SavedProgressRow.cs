using EFK2.Core.Initialization.Interfaces;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFK2.Features.Progression
{
	public class SavedProgressRow : MonoBehaviour, IInitializable<RowArguments>
	{
		[Header("Source Text")]
		[SerializeField] private TMP_Text _saveTitle;
		[SerializeField] private TMP_Text _saveDescription;

		[Header("Source Image")]
		[SerializeField] private Image _saveIcon;

		[Header("Source Button")]
		[SerializeField] private Button _loadButton;
		[SerializeField] private Button _deleteButton;

		private ProgressData _progressData;

		public event Action<ProgressData> LoadRequest;
		public event Action<ProgressData> DeleteRequest;

		private void OnEnable()
		{
			_loadButton.onClick.AddListener(OnLoadButtonClicked);
			_deleteButton.onClick.AddListener(OnDeleteButtonClicked);
		}

		private void OnDisable()
		{
			_loadButton.onClick.RemoveListener(OnLoadButtonClicked);
			_deleteButton.onClick.RemoveListener(OnDeleteButtonClicked);
		}

		private void OnDestroy()
		{
			LoadRequest = null;
			DeleteRequest = null;
		}

		public void Initialize(RowArguments args)
		{
			_progressData = args.ProgressData;

			FillFields(args.ProgressSprite, args.Progress, args.SaveText, args.DifficultText);
		}

		private void OnLoadButtonClicked() => LoadRequest?.Invoke(_progressData);
		private void OnDeleteButtonClicked() => DeleteRequest?.Invoke(_progressData);

		private void FillFields(Sprite progressSprite, string progress, string saveText, string difficultText)
		{
			_saveTitle.text = string.Format(_progressData.Title, saveText);

			_saveDescription.text = $"{progress}, {difficultText}: {_progressData.DifficultName}";

			_saveIcon.sprite = progressSprite;
		}
	}

	public readonly struct RowArguments
	{
		public RowArguments(ProgressData progressData, string progress, string saveText, string difficultText, Sprite progressSprite)
		{
			ProgressData = progressData;
			Progress = progress;
			SaveText = saveText;
			DifficultText = difficultText;
			ProgressSprite = progressSprite;
		}

		public ProgressData ProgressData { get; }
		public string Progress { get; }
		public string SaveText { get; }
		public string DifficultText { get; }
		public Sprite ProgressSprite { get; }
	}
}