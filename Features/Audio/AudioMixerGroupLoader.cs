using EFK2.Core.Extensions;
using EFK2.Core.Providers.Asset.Distributor.Interfaces;
using UnityEngine;
using UnityEngine.Audio;

namespace EFK2.Features.Audio
{
	[RequireComponent(typeof(AudioSource))]
	public class AudioMixerGroupLoader : MonoBehaviour, IAssetConsumer<AudioMixer>
	{
		[SerializeField] private AudioGroup _mixerGroup;

		public void SetAsset(AudioMixer asset)
		{
			AudioSource audioSource = GetComponent<AudioSource>();

			audioSource.outputAudioMixerGroup = asset.GetAudioGroup(_mixerGroup);
		}
	}

	public enum AudioGroup : byte
	{
		Master,
		Music,
		Sounds
	}
}
