using Cysharp.Threading.Tasks;

namespace EFK2.Core.Initialization.Async.Interfaces
{
	public interface IAsyncInitializable
	{
		UniTask InitializeAsync();
	}
}
