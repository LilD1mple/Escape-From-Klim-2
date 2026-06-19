using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Caching;
using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Tracking;
using EFK2.Core.Providers.Asset.Tracking.Interfaces;
using EFK2.Features.Audio.Providers.Interfaces;
using System;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Audio.Providers
{
	public sealed class AddressablePlaylistProvider : IPlaylistLoader, IPlaylistReleaser, IDisposable
	{
		private readonly ITrackedAssetLoader<MusicPlaylist> _trackedAssetLoader;
		private readonly ITrackedAssetReleaser<MusicPlaylist> _trackedAssetReleaser;

		[Inject]
		public AddressablePlaylistProvider(IAssetProviderFactory assetProviderFactory)
		{
			var sessionCache = new AssetSessionCache<MusicPlaylist>(assetProviderFactory.GetLoader<MusicPlaylist>(), assetProviderFactory.GetDisposer<MusicPlaylist>(), TrackingPolicy.TrackLastOnly, CachePolicy.Temporary);

			_trackedAssetLoader = sessionCache;
			_trackedAssetReleaser = sessionCache;
		}

		public async UniTask<PlaylistModel> LoadPlaylistAsync(AssetReferenceT<MusicPlaylist> playlistReference)
		{
			var playlist = await _trackedAssetLoader.LoadTrackedAsync(playlistReference);

			return playlist != null ? new PlaylistModel(playlist.MusicTracks) : null;
		}

		public void ReleaseCurrentPlaylist()
		{
			_trackedAssetReleaser.ReleaseAllTracked();
		}

		public void Dispose()
		{
			_trackedAssetReleaser?.Dispose();
		}
	}
}
