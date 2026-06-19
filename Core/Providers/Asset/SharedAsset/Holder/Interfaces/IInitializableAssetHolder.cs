using Cysharp.Threading.Tasks;

namespace EFK2.Core.Providers.Asset.Holder.Interfaces
{
	public interface IInitializableAssetHolder
	{
		UniTask InitializationTask { get; }
	}
}
