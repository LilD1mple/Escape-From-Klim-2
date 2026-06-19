using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace EFK2.Features.Progression
{
	public class ProgressSaver : MonoBehaviour
	{
		[Header("Source")]
		[SerializeField] private AssetReferenceSprite _progressSpriteReference;
		[SerializeField] private int _dialogIndex;
		[SerializeField] private string _progress;

		private IProgressService _progressService;

		[Inject]
		public void Construct(IProgressService progressService)
		{
			_progressService = progressService;
		}

		public void SaveProgress()
		{
			_progressService.AddProgress(_dialogIndex, _progress, _progressSpriteReference.AssetGUID);
		}
	}
}