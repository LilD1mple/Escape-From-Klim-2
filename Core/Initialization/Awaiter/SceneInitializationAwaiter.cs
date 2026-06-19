using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Awaiter.Interfaces;

namespace EFK2.Core.Initialization.Awaiter
{
	public sealed class SceneInitializationAwaiter : ISceneInitializationAwaiter, ISceneInitializationNotifier
	{
		private UniTaskCompletionSource _completionSource;

		public UniTask Awaitable => _completionSource.Task;

		public SceneInitializationAwaiter()
		{
			_completionSource = new UniTaskCompletionSource();
			_completionSource.TrySetResult();
		}

		public void Reset()
		{
			_completionSource = new UniTaskCompletionSource();
		}

		public void SignalCompletion()
		{
			_completionSource.TrySetResult();
		}
	}
}
