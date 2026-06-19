using System;

namespace EFK2.Features.Progression
{
	[Serializable]
	public readonly struct ProgressData
	{
		public ProgressData(string title, string date, string progress, string progressSpriteKey, string difficultName, int dialogIndex)
		{
			Title = title;
			Date = date;
			Progress = progress;
			ProgressSpriteKey = progressSpriteKey;
			DifficultName = difficultName;
			DialogIndex = dialogIndex;
		}

		public string Title { get; }
		public string Date { get; }
		public string Progress { get; }
		public string ProgressSpriteKey { get; }
		public string DifficultName { get; }
		public int DialogIndex { get; }
	}
}
