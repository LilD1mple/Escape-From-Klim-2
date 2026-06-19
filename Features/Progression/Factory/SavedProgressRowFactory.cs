using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Interfaces;
using EFK2.Core.Instantiate.Interfaces;
using EFK2.Features.Progression.Factory.Interfaces;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Progression
{
	public sealed class SavedProgressRowFactory : ISavedProgressRowCreator, ISavedProgressRowReleaser
	{
		private readonly AssetReferenceGameObject _rowReference;

		private readonly IAssetCreator _assetCreator;
		private readonly IAssetReleaser _assetReleaser;

		[Inject]
		public SavedProgressRowFactory(IAssetCreator assetCreator, IAssetReleaser assetReleaser, AssetReferenceGameObject rowReference)
		{
			_assetCreator = assetCreator;
			_assetReleaser = assetReleaser;
			_rowReference = rowReference;
		}

		public async UniTask<SavedProgressRow> CreateAsync(Transform parent, RowArguments arg)
		{
			var instanceGo = await _assetCreator.InstantiateAsync(_rowReference, parent);

			if (instanceGo != null && instanceGo.TryGetComponent(out IInitializable<RowArguments> initializablle))
			{
				initializablle.Initialize(arg);
			}

			return instanceGo.GetComponent<SavedProgressRow>();
		}

		public void Release(SavedProgressRow row)
		{
			if (row != null)
			{
				_assetReleaser.ReleaseInstance(row.gameObject);
			}
		}
	}
}
