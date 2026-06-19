using Cysharp.Threading.Tasks;
using EFK2.Core.Events;
using EFK2.Core.Events.Signals;
using EFK2.Features.Player.Inputs.Keyboard.Interfaces;
using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;
using ZLinq;

namespace EFK2.Features.Player.Inputs.Keyboard
{
	public sealed class KeyboardInputService : IKeyboardInputService, IKeyboardUpdateService, IKeyboardInputRebindService, IInputEventProvider, IInitializable, ITickable
	{
		private bool _isWaitingForKey = false;

		private readonly Dictionary<string, KeyCode> _keyValuePairs = new()
		{
			{ InputConstants.RunKey, KeyCode.LeftShift },
			{ InputConstants.CrouchKey, KeyCode.LeftControl },
			{ InputConstants.InteractKey, KeyCode.E },
			{ InputConstants.ThrowKey, KeyCode.Tab },
			{ InputConstants.JumpKey, KeyCode.Space },
			{ InputConstants.AttackKey, KeyCode.Mouse0 },
			{ InputConstants.LightningSpellAttackKey, KeyCode.R },
			{ InputConstants.TemporaryExplosionSpellAttackKey, KeyCode.T },
			{ InputConstants.PauseKey, KeyCode.Escape }
		};

		private readonly Dictionary<string, Action> _keyDownActions = new();
		private readonly Dictionary<string, Action> _keyUpActions = new();
		private readonly Dictionary<string, Action> _keyHeldActions = new();

		private readonly Dictionary<KeyCode, Action> _keyCodeDownActions = new();
		private readonly Dictionary<KeyCode, Action> _keyCodeUpActions = new();
		private readonly Dictionary<KeyCode, Action> _keyCodeHeldActions = new();

		private readonly Dictionary<KeyCode, string> _keyCodeToActionMap = new();

		private readonly EventBus _eventBus;

		public event Action<string> OnRebindStarted;
		public event Action<string, KeyCode> OnRebindFinished;

		[Inject]
		public KeyboardInputService(EventBus eventBus)
		{
			_eventBus = eventBus;
		}

		public IReadOnlyDictionary<string, KeyCode> KeyValues => _keyValuePairs;

		public void Initialize()
		{
			FillKeycodesToAction();
		}

		public void SubscribeKeyDown(string key, Action callback)
		{
			Subscribe(key, callback, _keyDownActions);
		}

		public void UnsubscribeKeyDown(string key, Action callback)
		{
			Unsubscribe(key, callback, _keyDownActions);
		}

		public void SubscribeKeyDown(KeyCode keyCode, Action callback)
		{
			Subscribe(keyCode, callback, _keyCodeDownActions);
		}

		public void UnsubscribeKeyDown(KeyCode keyCode, Action callback)
		{
			Unsubscribe(keyCode, callback, _keyCodeDownActions);
		}

		public void SubscribeKeyUp(string key, Action callback)
		{
			Subscribe(key, callback, _keyUpActions);
		}

		public void UnsubscribeKeyUp(string key, Action callback)
		{
			Unsubscribe(key, callback, _keyUpActions);
		}

		public void SubscribeKeyUp(KeyCode keyCode, Action callback)
		{
			Subscribe(keyCode, callback, _keyCodeUpActions);
		}

		public void UnsubscribeKeyUp(KeyCode keyCode, Action callback)
		{
			Unsubscribe(keyCode, callback, _keyCodeUpActions);
		}

		public void SubscribeKeyHeld(string key, Action callback)
		{
			Subscribe(key, callback, _keyHeldActions);
		}

		public void UnsubscribeKeyHeld(string key, Action callback)
		{
			Unsubscribe(key, callback, _keyHeldActions);
		}

		public void SubscribeKeyHeld(KeyCode keyCode, Action callback)
		{
			Subscribe(keyCode, callback, _keyCodeHeldActions);
		}

		public void UnsubscribeKeyHeld(KeyCode keyCode, Action callback)
		{
			Unsubscribe(keyCode, callback, _keyCodeHeldActions);
		}

		public Vector2 GetMoveInput()
		{
			float moveX = Input.GetAxisRaw(InputConstants.HorizontalAxis);
			float moveZ = Input.GetAxisRaw(InputConstants.VerticalAxis);

			return new Vector2(moveZ, moveX);
		}

		public Vector2 GetSmoothMoveInput()
		{
			float moveX = Input.GetAxis(InputConstants.HorizontalAxis);
			float moveZ = Input.GetAxis(InputConstants.VerticalAxis);

			return new Vector2(moveZ, moveX);
		}

		public bool GetCurrentPressedKey(out KeyCode pressedKey)
		{
			Array allKeys = Enum.GetValues(typeof(KeyCode));

			for (int i = 0; i < allKeys.Length; i++)
			{
				KeyCode tempKey = (KeyCode)allKeys.GetValue(i);

				if (Input.GetKeyDown(tempKey))
				{
					pressedKey = tempKey;

					return true;
				}
			}

			pressedKey = default;

			return false;
		}

		public bool SetKey(string key, KeyCode keyCode)
		{
			if (_keyValuePairs.ContainsKey(key) == false)
				throw new ArgumentException(nameof(key));

			if (_keyValuePairs.ContainsValue(keyCode))
				return false;

			AssignNewKey(key, keyCode);

			return true;
		}

		public void ResetKey(string key, KeyCode defaultKey)
		{
			AssignNewKey(key, defaultKey);
		}

		public void Tick()
		{
			var keysToCheck = _keyValuePairs.Values
				.AsValueEnumerable()
				.Concat(_keyCodeDownActions.Keys)
				.Concat(_keyCodeUpActions.Keys)
				.Concat(_keyCodeHeldActions.Keys)
				.ToHashSet();

			foreach (var keyCode in keysToCheck)
			{
				ProcessKeyEventType(keyCode, Input.GetKeyDown, _keyCodeDownActions, _keyDownActions);
				ProcessKeyEventType(keyCode, Input.GetKeyUp, _keyCodeUpActions, _keyUpActions);
				ProcessKeyEventType(keyCode, Input.GetKey, _keyCodeHeldActions, _keyHeldActions);
			}
		}

		public void StartRebinding(string actionToRebind)
		{
			if (_isWaitingForKey)
				return;

			WaitForKeyInput(actionToRebind).Forget();
		}

		private void AssignNewKey(string key, KeyCode newKeyCode)
		{
			if (_keyValuePairs.TryGetValue(key, out KeyCode oldKeyCode))
			{
				if (_keyCodeToActionMap.ContainsKey(oldKeyCode) && _keyCodeToActionMap[oldKeyCode] == key)
				{
					_keyCodeToActionMap.Remove(oldKeyCode);
				}
			}

			_keyValuePairs[key] = newKeyCode;

			_keyCodeToActionMap[newKeyCode] = key;

			_eventBus.Raise(new InputKeyChangedSignal(key, newKeyCode));
		}

		private void Subscribe(string key, Action callback, Dictionary<string, Action> actions)
		{
			if (_keyValuePairs.ContainsKey(key) == false)
				return;

			if (actions.ContainsKey(key) == false)
				actions[key] = null;

			actions[key] += callback;
		}

		private void Unsubscribe(string key, Action callback, Dictionary<string, Action> actions)
		{
			if (actions.ContainsKey(key) == false)
				return;

			actions[key] -= callback;
		}

		private void Subscribe(KeyCode keyCode, Action callback, Dictionary<KeyCode, Action> actions)
		{
			if (actions.ContainsKey(keyCode) == false)
				actions[keyCode] = null;

			actions[keyCode] += callback;
		}

		private void Unsubscribe(KeyCode keyCode, Action callback, Dictionary<KeyCode, Action> actions)
		{
			if (actions.ContainsKey(keyCode) == false)
				return;

			actions[keyCode] -= callback;
		}

		private void ProcessKeyEventType(KeyCode keyCode, Func<KeyCode, bool> inputCheck, IReadOnlyDictionary<KeyCode, Action> directActions, IReadOnlyDictionary<string, Action> namedActions)
		{
			if (inputCheck(keyCode) == false)
				return;

			if (directActions.TryGetValue(keyCode, out var directAction))
				directAction?.Invoke();

			if (_keyCodeToActionMap.TryGetValue(keyCode, out var actionName) && namedActions.TryGetValue(actionName, out var namedAction))
				namedAction?.Invoke();
		}

		private void FillKeycodesToAction()
		{
			foreach (var pair in _keyValuePairs)
			{
				if (_keyCodeToActionMap.ContainsKey(pair.Value) == false)
				{
					_keyCodeToActionMap[pair.Value] = pair.Key;
				}
			}
		}

		private async UniTask WaitForKeyInput(string action)
		{
			_isWaitingForKey = true;
			OnRebindStarted?.Invoke(action);

			KeyCode oldKey = _keyValuePairs[action];
			KeyCode newKey = KeyCode.None;

			await UniTask.WaitUntil(() =>
			{
				if (GetCurrentPressedKey(out KeyCode tempKey))
				{
					newKey = tempKey;
					return true;
				}

				return false;
			});

			if (_keyValuePairs.ContainsValue(newKey))
			{
				newKey = oldKey;
			}

			_isWaitingForKey = false;

			OnRebindFinished?.Invoke(action, newKey);
		}
	}
}