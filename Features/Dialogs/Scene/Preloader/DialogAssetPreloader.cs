using Cysharp.Threading.Tasks;
using EFK2.Features.Dialogs.Data.Models;
using EFK2.Features.Dialogs.Provider.Interfaces;
using EFK2.Features.Dialogs.Scenes.Preloader.Interfaces;
using Zenject;

namespace EFK2.Features.Dialogs.Scenes.Preloader
{
	public sealed class DialogAssetPreloader : IDialogAssetPreloader
	{
		private readonly IDialogAudioLoader _audioLoader;
		private readonly IDialogAudioReleaser _audioReleaser;

		private const int PreloadLookahead = 2;

		[Inject]
		public DialogAssetPreloader(IDialogAudioLoader audioLoader, IDialogAudioReleaser audioReleaser)
		{
			_audioLoader = audioLoader;
			_audioReleaser = audioReleaser;
		}

		public void NotifySentenceWillPlay(DialogSceneModel sceneModel, int sentenceIndex)
		{
			int releaseIndex = sentenceIndex - 1;

			if (releaseIndex >= 0 && releaseIndex < sceneModel.Sentences.Count)
			{
				var oldRef = sceneModel.Sentences[releaseIndex].AudioClipReference;

				_audioReleaser.ReleaseClip(oldRef);
			}

			for (int i = 1; i <= PreloadLookahead; i++)
			{
				int preloadIndex = sentenceIndex + i;

				if (preloadIndex < sceneModel.Sentences.Count)
				{
					var futureRef = sceneModel.Sentences[preloadIndex].AudioClipReference;

					_audioLoader.LoadClipAsync(futureRef).Forget();
				}
			}
		}

		public void ClearAll()
		{
			_audioReleaser.ReleaseAllClips();
		}
	}
}
