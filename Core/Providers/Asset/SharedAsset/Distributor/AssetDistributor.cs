using EFK2.Core.Providers.Asset.Distributor.Interfaces;
using EFK2.Core.Providers.Asset.Holder.Interfaces;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using Zenject;
using ZLinq;

namespace EFK2.Core.Providers.Asset.Distributor
{
	public sealed class AssetDistributor : IAssetDistributor
	{
		private readonly List<IInitializableAssetHolder> _allHolders;

		[Inject]
		public AssetDistributor(List<IInitializableAssetHolder> allHolders)
		{
			_allHolders = allHolders;
		}

		public void DistributeAssetsFor(GameObject targetRoot)
		{
			DistributeAsset<VolumeProfile>(targetRoot);
			DistributeAsset<AudioMixer>(targetRoot);
		}

		private void DistributeAsset<T>(GameObject targetRoot) where T : Object
		{
			var holder = _allHolders.AsValueEnumerable().OfType<ISharedAssetHolder<T>>().FirstOrDefault();

			if (holder == null)
				return;

			T asset = holder.Get();

			if (asset == null)
				return;

			var consumers = new List<IAssetConsumer<T>>();
			targetRoot.GetComponentsInChildren(true, consumers);

			for (int i = 0; i < consumers.Count; i++)
			{
				consumers[i].SetAsset(asset);
			}
		}
	}
}
