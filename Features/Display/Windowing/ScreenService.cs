using EFK2.Features.Display.ScreenService.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EFK2.Features.Display.ScreenService
{
	public sealed class ScreenService : IScreenService
	{
		private bool _isFullScreen;
		private int _resolutionIndex;

		private readonly Dictionary<string, (int, int)> _resolutions = new()
		{
			["1280x720"] = (1280, 720),
			["1920x1080"] = (1920, 1080),
			["2560x1440"] = (2560, 1440),
			["3840x2160"] = (3840, 2160)
		};

		public bool FullScreen => _isFullScreen;
		public int ResolutionIndex => _resolutionIndex;

		public void SetScreenResolution(int index)
		{
			AssingNewResolution(index);
		}

		public void SetScreenState(bool state)
		{
			SetScreen(state);
		}

		private void SetScreen(bool state)
		{
			_isFullScreen = state;

			Screen.fullScreen = state;
		}

		private void AssingNewResolution(int index)
		{
			if (index < 0 || index > _resolutions.Count - 1)
				throw new ArgumentOutOfRangeException(nameof(index));

			(int, int) resolutions = _resolutions.ElementAt(index).Value;

			_resolutionIndex = index;

			Screen.SetResolution(resolutions.Item1, resolutions.Item2, _isFullScreen);
		}
	}
}
