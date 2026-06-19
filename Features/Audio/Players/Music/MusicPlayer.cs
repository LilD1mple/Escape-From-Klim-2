using Cysharp.Threading.Tasks;
using EFK2.Features.Audio.Interfaces;
using EFK2.Features.Audio.Music.Interfaces;
using EFK2.Features.Audio.Providers.Interfaces;
using System;
using System.Threading;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Audio.Music
{
	public sealed class MusicPlayer : IMusicPlayer, IDisposable
	{
		private int _currentTrackIndex = -1;

		private PlaylistModel _currentPlaylist;

		private CancellationTokenSource _playLoopCts;

		private readonly IMusicService _musicService;
		private readonly ITrackLoader _playlistTrackProvider;

		public event Action<AudioClip> OnTrackChanged;

		[Inject]
		public MusicPlayer(IMusicService musicService, ITrackLoader playlistTrackProvider)
		{
			_musicService = musicService;
			_playlistTrackProvider = playlistTrackProvider;
		}

		public void PlayPlaylist(PlaylistModel playlist)
		{
			Stop();
			_currentPlaylist = playlist;
			PlayLoopAsync().Forget();
		}

		public void PlaySingleTrack(AudioClip clip)
		{
			Stop();
			OnTrackChanged?.Invoke(clip);
			_musicService.SetBackgroundMusic(clip);
		}

		public void Stop()
		{
			_playLoopCts?.Cancel();
			_playLoopCts?.Dispose();
			_playLoopCts = null;
			_musicService.ResetMusic(5f);
		}

		public void Dispose()
		{
			Stop();
		}

		private async UniTaskVoid PlayLoopAsync()
		{
			_playLoopCts = new CancellationTokenSource();
			_currentTrackIndex = -1;

			if (_currentPlaylist == null || _currentPlaylist.TrackReferences.Count == 0)
				return;

			while (_playLoopCts.IsCancellationRequested == false)
			{
				_currentTrackIndex = (_currentTrackIndex + 1) % _currentPlaylist.TrackReferences.Count;
				var trackRef = _currentPlaylist.TrackReferences[_currentTrackIndex];

				AudioClip clipToPlay = await _playlistTrackProvider.LoadAudioTrackAsync(trackRef);

				if (clipToPlay == null)
				{
					continue;
				}

				OnTrackChanged?.Invoke(clipToPlay);
				_musicService.SetBackgroundMusic(clipToPlay);

				await UniTask.Delay(TimeSpan.FromSeconds(clipToPlay.length), cancellationToken: _playLoopCts.Token);
			}
		}
	}
}
