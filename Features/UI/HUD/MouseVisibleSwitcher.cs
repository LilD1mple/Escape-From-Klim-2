using Cysharp.Threading.Tasks;
using EFK2.Core.Initialization.Awaiter.Interfaces;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.GameFlow.Pause.Interfaces;
using EFK2.Features.Player.Inputs.Mouse.Interfaces;
using UnityEngine;
using Zenject;

namespace EFK2.Features.UI.HUD
{
	public class MouseVisibleSwitcher : MonoBehaviour, IPauseable
	{
		[SerializeField] private bool _visible = true;
		[SerializeField] private bool _enableSwitchOnPause = true;

		private PauseService _pauseService;

		private ISceneInitializationAwaiter _sceneInitializationAwaiter;
		private IMouseInputService _mouseInputService;

		private void OnEnable()
		{
			_pauseService.Register(this);
		}

		private void OnDisable()
		{
			_pauseService.Unregister(this);
		}

		private void Start()
		{
			WaitForInitializationComplete().Forget();
		}

		[Inject]
		public void Construct(IMouseInputService mouseInputService, ISceneInitializationAwaiter sceneInitializationAwaiter, PauseService pauseService)
		{
			_pauseService = pauseService;
			_sceneInitializationAwaiter = sceneInitializationAwaiter;
			_mouseInputService = mouseInputService;
		}

		public void SetPause(bool isPaused)
		{
			if (_enableSwitchOnPause)
			{
				SetMouseState(isPaused);
			}
		}

		private void SetMouseState(bool state)
		{
			_mouseInputService.SetCursorState(state);
		}

		private async UniTask WaitForInitializationComplete()
		{
			await _sceneInitializationAwaiter.Awaitable;

			SetMouseState(_visible);
		}
	}
}