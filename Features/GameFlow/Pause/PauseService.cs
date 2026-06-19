using EFK2.Features.GameFlow.Pause.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace EFK2.Features.GameFlow.Pause
{
	public sealed class PauseService
	{
		private readonly List<IPauseable> _pauseables = new(16);

		public bool IsPaused { get; private set; } = false;

		public event Action<bool> PauseStateChange;

		public Func<bool> PauseRequest;
		public Func<bool> UnpauseRequest;

		public void Register(IPauseable pauseable)
		{
			if (_pauseables.Contains(pauseable))
				return;

			_pauseables.Add(pauseable);
		}

		public void Unregister(IPauseable pauseable)
		{
			if (_pauseables.Contains(pauseable) == false)
				return;

			_pauseables.Remove(pauseable);
		}

		public void TogglePause()
		{
			if (IsPaused)
			{
				RequestUnpause();
			}
			else
			{
				RequestPause();
			}
		}

		public void SetPause(bool shouldBePaused)
		{
			if (IsPaused == shouldBePaused)
			{
				return;
			}

			IsPaused = shouldBePaused;

			for (int i = 0; i < _pauseables.Count; i++)
			{
				_pauseables[i].SetPause(IsPaused);
			}

			PauseStateChange?.Invoke(IsPaused);
			Debug.Log($"[{nameof(PauseService)}] Состояние паузы изменено на: {IsPaused}");
		}

		private void RequestPause()
		{
			if (InvokeAllPauseHandlers(PauseRequest) == false)
			{
				Debug.Log($"[{nameof(PauseService)}] Постановка на паузу была отменена одним из подписчиков.");
				return;
			}

			SetPause(true);
		}

		private void RequestUnpause()
		{
			if (InvokeAllPauseHandlers(UnpauseRequest) == false)
			{
				Debug.Log($"[{nameof(PauseService)}] Снятие с паузы было отменено одним из подписчиков.");
				return;
			}

			SetPause(false);
		}

		private bool InvokeAllPauseHandlers(Func<bool> handlers)
		{
			if (handlers != null)
			{
				Delegate[] delegateHandlers = handlers.GetInvocationList();

				for (int i = 0; i < delegateHandlers.Length; i++)
				{
					Func<bool> handler = (Func<bool>)delegateHandlers[i];

					if (handler.Invoke() == false)
					{
						return false;
					}
				}

			}

			return true;
		}
	}
}
