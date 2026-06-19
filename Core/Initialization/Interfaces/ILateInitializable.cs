using Cysharp.Threading.Tasks;

namespace EFK2.Core.Initialization.Late.Interfaces
{
	public interface ILateInitializable
	{
		UniTask InitializationTask { get; }
		void Initialize();
	}
}
