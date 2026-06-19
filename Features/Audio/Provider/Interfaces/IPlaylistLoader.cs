using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Audio.Providers.Interfaces
{
	public interface IPlaylistLoader
	{
		UniTask<PlaylistModel> LoadPlaylistAsync(AssetReferenceT<MusicPlaylist> playlistReference);
	}
}
