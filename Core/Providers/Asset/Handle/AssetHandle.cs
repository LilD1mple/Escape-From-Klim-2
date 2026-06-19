using EFK2.Core.Providers.Asset.Handle.Interfaces;
using System;

namespace EFK2.Core.Providers.Asset.Handle
{
	public sealed class AssetHandle<T> : IAssetHandle<T> where T : UnityEngine.Object
	{
		private bool _isDisposed = false;

		public event Action<IAssetHandle<T>> OnDispose;

		public AssetHandle(string key, T asset)
		{
			Key = key;
			Asset = asset;
		}

		public string Key { get; }
		public T Asset { get; private set; }
		public bool IsValid => Asset != null && (Asset is not UnityEngine.Object obj || obj != null);
		public bool IsDisposed => _isDisposed;

		public void Dispose()
		{
			Asset = null;
			OnDispose?.Invoke(this);
			OnDispose = null;
			_isDisposed = true;
		}
	}
}
