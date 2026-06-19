using EFK2.Core.Extensions;
using EFK2.Features.Audio;
using EFK2.Features.Audio.Providers;
using EFK2.Features.Audio.View;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Infrastructure.Installers.Features.Audio
{
	public class MusicPlayerPresenterInstaller : MonoInstaller
	{
		[SerializeField] private AssetReferenceT<MusicPlaylist> _playlistReference;
		[SerializeField] private MusicPlayerView _musicPlayerView;

		public override void InstallBindings()
		{
			BindPlaylistProvider();

			BindPresenter();
		}

		private void BindPresenter()
		{
			Container.BindInterfacesAndSelfToSingleNonLazyWithArguments<MusicPlayerPresenter>(_playlistReference, _musicPlayerView);
		}

		private void BindPlaylistProvider()
		{
			Container.BindInterfacesAndSelfToSingleNonLazy<AddressablePlaylistProvider>();
		}
	}
}
