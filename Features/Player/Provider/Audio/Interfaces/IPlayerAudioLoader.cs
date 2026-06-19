using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Player.Provider.Audio.Interfaces
{
	public interface IPlayerAudioLoader
	{
		UniTask<AudioClip> LoadAudioAsync(AssetReferenceT<AudioClip> audioReference);
	}
}
