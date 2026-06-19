using UnityEngine;

namespace EFK2.Core.Providers.Asset.Distributor.Interfaces
{
	public interface IAssetDistributor
	{
		void DistributeAssetsFor(GameObject targetRoot);
	}
}
