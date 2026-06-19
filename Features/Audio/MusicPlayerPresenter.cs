using Cysharp.Threading.Tasks;
using EFK2.Core.Events;
using EFK2.Core.Events.Interfaces;
using EFK2.Core.Events.Signals;
using EFK2.Core.Initialization.Async.Interfaces;
using EFK2.Features.Audio.Music.Interfaces;
using EFK2.Features.Audio.Providers.Interfaces;
using EFK2.Features.Audio.View;
using EFK2.Features.GameFlow.Start;
using EFK2.Features.GameFlow.Start.Interfaces;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Audio
{
	public sealed class MusicPlayerPresenter : IAsyncInitializable, IStartable, IInitializable, IDisposable, IEventReceiver<PlayerDiedSignal>, IEventReceiver<AllWavesCompleteSignal>
	{
		private PlaylistModel _playlist;

		private readonly UniqueId _uniqueId = new();
		private readonly MusicPlayerView _view;
		private readonly AssetReferenceT<MusicPlaylist> _playlistReference;

		private readonly EventBus _eventBus;
		private readonly StartableService _startableService;

		private readonly IMusicPlayer _playlistPlayer;
		private readonly IPlaylistLoader _playlistProvider;

		[Inject]
		public MusicPlayerPresenter(
			IPlaylistLoader playlistProvider, IMusicPlayer playlistPlayer, StartableService startableService, EventBus eventBus,
			AssetReferenceT<MusicPlaylist> playlistReference, MusicPlayerView musicPlayerView)
		{
			_eventBus = eventBus;
			_playlistReference = playlistReference;
			_playlistProvider = playlistProvider;
			_view = musicPlayerView;
			_playlistPlayer = playlistPlayer;
			_startableService = startableService;
		}

		public UniqueId Id => _uniqueId;

		public async UniTask InitializeAsync()
		{
			await LoadPlaylistAsync();
		}

		public void StartGame()
		{
			_playlistPlayer.PlayPlaylist(_playlist);
		}

		public void Initialize()
		{
			_eventBus.Subscribe(this as IEventReceiver<PlayerDiedSignal>);
			_eventBus.Subscribe(this as IEventReceiver<AllWavesCompleteSignal>);

			_startableService.Register(this);

			_playlistPlayer.OnTrackChanged += OnTrackChanged;
		}

		public void Dispose()
		{
			_eventBus.Unsubscribe(this as IEventReceiver<AllWavesCompleteSignal>);
			_eventBus.Unsubscribe(this as IEventReceiver<PlayerDiedSignal>);

			_startableService.Unregister(this);

			_playlistPlayer.OnTrackChanged -= OnTrackChanged;
			_playlistPlayer.Stop();
		}

		public void OnEvent(PlayerDiedSignal @event)
		{
			_playlistPlayer.Stop();
		}

		public void OnEvent(AllWavesCompleteSignal @event)
		{
			_playlistPlayer.Stop();
		}

		private async UniTask LoadPlaylistAsync()
		{
			var playlistModel = await _playlistProvider.LoadPlaylistAsync(_playlistReference);

			if (playlistModel == null)
			{
				Debug.LogError($"[{nameof(MusicPlayerPresenter)}] Не удалось загрузить плейлист с музыкой.");
				return;
			}

			_playlist = playlistModel;
		}

		private void OnTrackChanged(AudioClip newClip)
		{
			_view?.ViewMusic(newClip);
		}
	}
}
