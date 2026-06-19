using Cysharp.Threading.Tasks;

namespace EFK2.Core.Initialization.Awaiter.Interfaces
{
	public interface ISceneInitializationAwaiter
	{
		UniTask Awaitable { get; }
	}
}
