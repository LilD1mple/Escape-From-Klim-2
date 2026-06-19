using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Awaiter.Interfaces;
using EFK2.Core.SaveLoad.IO.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.UI
{
	public class SplashScreenActivator : MonoBehaviour
	{
		[SerializeField] private GameObject _mainPanels;
		[SerializeField] private Animator _splashScreenAnimator;
		[SerializeField] private Animator _mainPanelsAnimator;
		[SerializeField] private Animator _homePanelAnimator;

		private ISceneInitializationAwaiter _sceneInitializationAwaiter;
		private IUnsecuredSaveLoadService _saveLoadService;

		private const string SplashOut = "Splash Out";
		private const string SplashDisabled = "Splash Disabled";
		private const string PanelIn = "Panel In";

		private const string SplashScreenKey = "SplashScreen";
		private const string FileName = "Other.es3";

		private void Start()
		{
			WaitForInitializationComplete().Forget();
		}

		[Inject]
		public void Construct(ISceneInitializationAwaiter sceneInitializationAwaiter, IUnsecuredSaveLoadService saveLoadService)
		{
			_sceneInitializationAwaiter = sceneInitializationAwaiter;
			_saveLoadService = saveLoadService;
		}

		private async UniTask WaitForInitializationComplete()
		{
			await _sceneInitializationAwaiter.Awaitable;

			AnimateSplashScreen();
		}

		private void AnimateSplashScreen()
		{
			bool disableSplashScreen = _saveLoadService.Load(SplashScreenKey, false, FileName);

			if (disableSplashScreen)
			{
				_splashScreenAnimator.gameObject.SetActive(true);
				_splashScreenAnimator.Play(SplashOut);
				_mainPanels.SetActive(true);
				_mainPanelsAnimator.Play(SplashDisabled);
				_homePanelAnimator.Play(PanelIn);
				return;
			}

			_splashScreenAnimator.gameObject.SetActive(true);

			_saveLoadService.Save(SplashScreenKey, true, FileName);
		}
	}
}
