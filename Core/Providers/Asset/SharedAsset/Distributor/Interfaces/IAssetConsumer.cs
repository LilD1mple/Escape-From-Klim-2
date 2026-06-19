namespace EFK2.Core.Providers.Asset.Distributor.Interfaces
{
	public interface IAssetConsumer<T> where T : UnityEngine.Object
	{
		void SetAsset(T asset);
	}
}
