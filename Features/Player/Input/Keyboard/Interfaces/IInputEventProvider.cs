using System;
using UnityEngine;

namespace EFK2.Features.Player.Inputs.Keyboard.Interfaces
{
	public interface IInputEventProvider
	{
		void SubscribeKeyDown(string key, Action callback);
		void UnsubscribeKeyDown(string key, Action callback);

		void SubscribeKeyUp(string key, Action callback);
		void UnsubscribeKeyUp(string key, Action callback);

		void SubscribeKeyHeld(string key, Action callback);
		void UnsubscribeKeyHeld(string key, Action callback);

		void SubscribeKeyDown(KeyCode keyCode, Action callback);
		void UnsubscribeKeyDown(KeyCode keyCode, Action callback);

		void SubscribeKeyUp(KeyCode keyCode, Action callback);
		void UnsubscribeKeyUp(KeyCode keyCode, Action callback);

		void SubscribeKeyHeld(KeyCode keyCode, Action callback);
		void UnsubscribeKeyHeld(KeyCode keyCode, Action callback);
	}
}
