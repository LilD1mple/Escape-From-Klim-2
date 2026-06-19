using EFK2.Features.Display.FPSCounter.View.Interfaces;
using System;
using TMPro;
using Zenject;

namespace EFK2.Features.Display.FPSCounter.View
{
	public sealed class FPSCounerTextRegistry : IInitializable, IDisposable
	{
		private readonly TMP_Text _currentText;
		private readonly IFPSCounterView _fPSCounterView;

		[Inject]
		public FPSCounerTextRegistry(IFPSCounterView fPSCounterView, TMP_Text currentText)
		{
			_fPSCounterView = fPSCounterView;
			_currentText = currentText;
		}

		public void Initialize() => _fPSCounterView.RegisterText(_currentText);
		public void Dispose() => _fPSCounterView.UnregisterText();
	}
}
