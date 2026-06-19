using EFK2.Core.Providers.Asset.Factory.Interfaces;
using EFK2.Core.Providers.Asset.Interfaces;
using Zenject;

namespace EFK2.Core.Providers.Asset.Factory
{
	public sealed class AssetProviderFactory : IAssetProviderFactory
	{
		private readonly DiContainer _container;

		[Inject]
		public AssetProviderFactory(DiContainer container)
		{
			_container = container;
		}

		public IAssetDisposer<T> GetDisposer<T>() where T : UnityEngine.Object
		{
			return _container.TryResolve<IAssetDisposer<T>>();
		}

		public IAssetLoader<T> GetLoader<T>() where T : UnityEngine.Object
		{
			return _container.TryResolve<IAssetLoader<T>>();
		}
	}
}
