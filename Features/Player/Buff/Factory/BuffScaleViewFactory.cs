using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Interfaces;
using EFK2.Core.Instantiate.Interfaces;
using EFK2.Features.Player.Buff.Factory.Interfaces;
using EFK2.Features.Player.Buff.View;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Player.Buff.Factory
{
	public sealed class BuffScaleViewFactory : IBuffScaleCreator, IBuffScaleReleaser
	{
		private readonly AssetReferenceGameObject _buffScaleReference;

		private readonly IAssetCreator _assetCreator;
		private readonly IAssetReleaser _assetReleaser;

		[Inject]
		public BuffScaleViewFactory(IAssetCreator assetCreator, IAssetReleaser assetReleaser, AssetReferenceGameObject buffScaleReference)
		{
			_assetCreator = assetCreator;
			_assetReleaser = assetReleaser;
			_buffScaleReference = buffScaleReference;
		}

		public async UniTask<BuffScaleView> CreateViewAsync(Transform parent, BuffViewArguments args)
		{
			var instanceGo = await _assetCreator.InstantiateAsync(_buffScaleReference, parent);

			if (instanceGo != null && instanceGo.TryGetComponent(out IInitializable<BuffViewArguments> initializablle))
			{
				initializablle.Initialize(args);
			}

			return instanceGo.GetComponent<BuffScaleView>();
		}

		public void Release(BuffScaleView view)
		{
			if (view != null)
			{
				_assetReleaser.ReleaseInstance(view.gameObject);
			}
		}
	}

	public readonly struct BuffViewArguments
	{
		public BuffViewArguments(Sprite iconSprite, Color color, float duration)
		{
			IconSprite = iconSprite;
			Color = color;
			Duration = duration;
		}

		public Sprite IconSprite { get; }
		public Color Color { get; }
		public float Duration { get; }
	}
}
