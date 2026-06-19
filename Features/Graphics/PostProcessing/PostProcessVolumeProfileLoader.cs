using EFK2.Core.Providers.Asset.Distributor.Interfaces;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFK2.Features.Graphics.PostProcess
{
	public class PostProcessVolumeProfileLoader : MonoBehaviour, IAssetConsumer<VolumeProfile>
	{
		[SerializeField] private Volume _volume;

		public void SetAsset(VolumeProfile asset)
		{
			_volume.sharedProfile = asset;
		}
	}
}
