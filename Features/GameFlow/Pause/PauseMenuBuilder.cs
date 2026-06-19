using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Late.Interfaces;
using EFK2.Core.Instantiate;
using EFK2.Core.Instantiate.Interfaces;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.GameFlow.Pause
{
	public sealed class PauseMenuBuilder : ILateInitializable
	{
		private UniTaskCompletionSource _completionSource;

		private readonly AssetReferenceGameObject _pauseMenuReference;

		private readonly IAssetCreator _assetCreator;

		[Inject]
		public PauseMenuBuilder(IAssetCreator assetCreator, AssetReferenceGameObject pauseMenuReference)
		{
			_assetCreator = assetCreator;
			_pauseMenuReference = pauseMenuReference;
		}

		public UniTask InitializationTask => _completionSource.Task;

		public void Initialize()
		{
			InstantiatePauseMenuAsync().Forget();
		}

		private async UniTask InstantiatePauseMenuAsync()
		{
			_completionSource = new UniTaskCompletionSource();

			await _assetCreator.InstantiateAsync(_pauseMenuReference, context: InstantiationContext.Global);

			_completionSource.TrySetResult();
		}
	}
}
