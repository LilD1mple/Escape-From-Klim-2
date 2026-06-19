using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Audio.Providers.Interfaces
{
	public interface ITrackLoader
	{
		UniTask<AudioClip> LoadAudioTrackAsync(AssetReferenceT<AudioClip> trackReference);
	}
}
