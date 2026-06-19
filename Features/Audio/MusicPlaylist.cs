using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Audio
{
	[CreateAssetMenu(fileName = "NewMusicPlaylist", menuName = "Game/Audio/Music Playlist")]
	public class MusicPlaylist : ScriptableObject
	{
		[SerializeField] private List<AssetReferenceT<AudioClip>> _musicTracks;

		public List<AssetReferenceT<AudioClip>> MusicTracks => _musicTracks;
	}
}
