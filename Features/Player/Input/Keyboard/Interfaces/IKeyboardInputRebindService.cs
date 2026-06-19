using System;
using UnityEngine;

namespace EFK2.Features.Player.Inputs.Keyboard.Interfaces
{
	public interface IKeyboardInputRebindService
	{
		event Action<string> OnRebindStarted;
		event Action<string, KeyCode> OnRebindFinished;
		void StartRebinding(string actionToRebind);
	}
}
