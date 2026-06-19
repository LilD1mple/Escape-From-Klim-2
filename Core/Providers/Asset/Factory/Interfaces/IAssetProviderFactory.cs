using EFK2.Core.Providers.Asset.Interfaces;

namespace EFK2.Core.Providers.Asset.Factory.Interfaces
{
	public interface IAssetProviderFactory
	{
		IAssetLoader<T> GetLoader<T>() where T : UnityEngine.Object;
		IAssetDisposer<T> GetDisposer<T>() where T : UnityEngine.Object;
	}
}
