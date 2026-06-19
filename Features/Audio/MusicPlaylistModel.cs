using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Audio
{
	public sealed class PlaylistModel
	{
		private readonly IReadOnlyList<AssetReferenceT<AudioClip>> _trackReferences;

		public PlaylistModel(IReadOnlyList<AssetReferenceT<AudioClip>> trackReferences)
		{
			_trackReferences = trackReferences;
		}

		public IReadOnlyList<AssetReferenceT<AudioClip>> TrackReferences => _trackReferences;
	}
}
