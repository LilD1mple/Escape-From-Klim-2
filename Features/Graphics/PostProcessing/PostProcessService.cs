using Cysharp.Threading.Tasks;
using EFK2.Core.Providers.Asset.Holder.Interfaces;
using EFK2.Features.Graphics.PostProcess.Interfaces;
using System.Collections.Generic;
using UnityEngine.Rendering;
using Zenject;

namespace EFK2.Features.Graphics.PostProcess
{
	public sealed class PostProcessService : IPostProcessService, IInitializable
	{
		private bool _isPostProcessEnabled = true;

		private VolumeProfile _volumeProfile;

		private readonly ISharedAssetHolder<VolumeProfile> _assetHolder;

		[Inject]
		public PostProcessService(ISharedAssetHolder<VolumeProfile> assetHolder)
		{
			_assetHolder = assetHolder;
		}

		public void Initialize()
		{
			LoadAudioMixerAsync().Forget();
		}

		public void SetPostProcessEnable(bool enable)
		{
			SetProfileEnable(enable);
		}

		private async UniTaskVoid LoadAudioMixerAsync()
		{
			await _assetHolder.InitializationTask;

			_volumeProfile = _assetHolder.Get();

			SetPostProcessEnable(_isPostProcessEnabled);
		}

		private void SetProfileEnable(bool enable)
		{
			_isPostProcessEnabled = enable;

			if (_volumeProfile != null)
			{
				List<VolumeComponent> volumeComponents = _volumeProfile.components;

				for (int i = 0; i < volumeComponents.Count; i++)
				{
					volumeComponents[i].active = enable;
				}
			}
		}
	}
}
