using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace EFK2.Features.UI.HUD.ScreenEffect
{
	public sealed class FadableGraphicGroup
	{
		private readonly CanvasGroup _canvasGroup;
		private readonly List<Graphic> _childGraphics;

		public FadableGraphicGroup(CanvasGroup canvasGroup)
		{
			_canvasGroup = canvasGroup;

			_childGraphics = new List<Graphic>();
			canvasGroup.GetComponentsInChildren(true, _childGraphics);
		}

		public Tween DOFade(float endValue, float duration)
		{
			return _canvasGroup.DOFade(endValue, duration);
		}

		public void SetColor(Color color)
		{
			for (int i = 0; i < _childGraphics.Count; i++)
			{
				_childGraphics[i].color = color;
			}
		}

		public override int GetHashCode() => _canvasGroup.GetHashCode();
		public override bool Equals(object obj) => obj is FadableGraphicGroup other && other._canvasGroup == _canvasGroup;
	}
}
