using System;

namespace EFK2.Core.Providers.Asset.Handle.Interfaces
{
	public interface IAssetHandle<T> : IDisposable where T : UnityEngine.Object
	{
		T Asset { get; }
		string Key { get; }
		bool IsValid { get; }
		bool IsDisposed { get; }

		event Action<IAssetHandle<T>> OnDispose;
	}
}
