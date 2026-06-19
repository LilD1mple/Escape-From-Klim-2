using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Features.Audio.Interfaces;
using EFK2.Features.Audio.Providers.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.UI.MainMenu
{
	public class MainMenuMusicPresenter : MonoBehaviour, IAsyncInitializable
	{
		[SerializeField] private AssetReferenceT<AudioClip> _backgroundAmbientClipReference;

		private ITrackLoader _trackLoader;
		private IMusicService _musicService;

		[Inject]
		public void Construct(ITrackLoader trackLoader, IMusicService musicService)
		{
			_trackLoader = trackLoader;
			_musicService = musicService;
		}

		public async UniTask InitializeAsync()
		{
			await LoadMainMenuMusic();
		}

		private async UniTask LoadMainMenuMusic()
		{
			if (_backgroundAmbientClipReference == null || _backgroundAmbientClipReference.RuntimeKeyIsValid() == false)
			{
				Debug.LogError($"[{nameof(MainMenuMusicPresenter)}] Не удалось загрузить трек, поскольку ссылка отсутствует или повреждена.");
				return;
			}

			AudioClip audioClip = await _trackLoader.LoadAudioTrackAsync(_backgroundAmbientClipReference);

			_musicService.SetBackgroundMusic(audioClip);
		}
	}
}