using EFK2.Features.Display.FPSCounter.Interfaces;
using EFK2.Features.Display.FPSCounter.View.Interfaces;
using EFK2.Features.GameFlow.Pause;
using EFK2.Features.GameFlow.Pause.Interfaces;
using System;
using TMPro;
using UnityEngine;
using Zenject;

namespace EFK2.Features.Display.FPSCounter.View
{
	public sealed class FPSCounterView : IFPSCounterView, IInitializable, IDisposable, ITickable, IPauseable
	{
		private bool _isPaused = false;
		private bool _isTextVisible = true;

		private float _timer = 0f;

		private TMP_Text _fpsText;

		private readonly float _fpsRefreshRate;

		private readonly IFPSCounterService _fPSCounterService;
		private readonly PauseService _pauseService;

		private const string _fpsTextConst = "{0} FPS";

		[Inject]
		public FPSCounterView(PauseService pauseService, IFPSCounterService fPSCounterService, float fpsRefreshRate = 0.004f)
		{
			_fPSCounterService = fPSCounterService;
			_fpsRefreshRate = fpsRefreshRate;
			_pauseService = pauseService;
		}

		public void RegisterText(TMP_Text currentText)
		{
			_fpsText = currentText;
			ApplyValueToCounter();
		}

		public void UnregisterText()
		{
			_fpsText = null;
		}

		public void Initialize()
		{
			_pauseService.Register(this);
		}

		public void Dispose()
		{
			_pauseService.Unregister(this);
		}

		public void Tick()
		{
			if (_isPaused || Time.unscaledTime < _timer || _fpsText == null)
				return;

			_timer = Time.unscaledTime + _fpsRefreshRate;

			OnFPSCountChanged(_fPSCounterService.GetFPSCount());
		}

		public void SetPause(bool isPaused)
		{
			_isPaused = isPaused;
		}

		public void SetCounterVisible(bool visible)
		{
			_isTextVisible = visible;
			ApplyValueToCounter();
		}

		private void ApplyValueToCounter()
		{
			if (_fpsText != null)
			{
				_fpsText.enabled = _isTextVisible;
			}
		}

		private void OnFPSCountChanged(int count)
		{
			_fpsText.text = string.Format(_fpsTextConst, count);
		}
	}
}