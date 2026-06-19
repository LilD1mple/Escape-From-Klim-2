namespace EFK2.Core.Providers.Asset.Holder.Interfaces
{
	public interface ISharedAssetHolder<T> : IInitializableAssetHolder where T : UnityEngine.Object
	{
		T Get();
	}
}
