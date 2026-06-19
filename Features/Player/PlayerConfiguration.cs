using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Player
{
	[CreateAssetMenu(fileName = "NewPlayerConfiguration", menuName = "Game/Player/Player Configuration")]
	public class PlayerConfiguration : ScriptableObject
	{
		[Header("Movement Settings")]
		[SerializeField, Range(1f, 20f)] private float _playerWalkSpeed = 3f;
		[SerializeField] private float _minRotateY = -90f;
		[SerializeField] private float _maxRotateY = 90f;

		[Header("Footstep Sounds")]
		[SerializeField] private bool _footStepSoundsEnabled = true;
		[SerializeField, ShowIf(nameof(_footStepSoundsEnabled))] private List<AssetReferenceT<AudioClip>> _footStepClipReferences;
		[SerializeField, Range(0f, 5f), ShowIf(nameof(_footStepSoundsEnabled))] private float _footStepSoundsDelay = 0.5f;
		[SerializeField, Range(0f, 10f), ShowIf(nameof(_footStepSoundsEnabled))] private float _minMoveFootStepMagnitude = 0.1f;
		[SerializeField, ShowIf(nameof(_footStepSoundsEnabled))] private float _delayFootStepSoundsOnRun = 0.4f;
		[SerializeField, ShowIf(nameof(_footStepSoundsEnabled))] private bool _randomPitchSoundEnabled = true;
		[SerializeField, ShowIf(nameof(_footStepSoundsEnabled))] private Vector2 _randomPitchRange = new(0.8f, 1f);

		[Header("Run Settings")]
		[SerializeField] private bool _runEnabled = true;
		[SerializeField, Range(1f, 30f), ShowIf(nameof(_runEnabled))] private float _runSpeed = 5f;

		[Header("Stamina Settings")]
		[SerializeField] private bool _staminaEnabled = true;
		[SerializeField, Range(1f, 100f), ShowIf(nameof(_staminaEnabled))] private float _staminaCount = 50f;
		[SerializeField, ShowIf(nameof(_staminaEnabled))] private float _staminaCost = 1f;
		[SerializeField, ShowIf(nameof(_staminaEnabled))] private float _staminaDelayRegeneration = 5f;
		[SerializeField, ShowIf(nameof(_staminaEnabled))] private float _regenerationConst = 1f;

		[Header("Jump Settings")]
		[SerializeField] private bool _jumpEnabled = true;
		[SerializeField, ShowIf(nameof(_jumpEnabled))] private float _jumpSpeed = 2f;
		[SerializeField, ShowIf(nameof(_jumpEnabled))] private float _gravityDownForce = 10f;

		[Header("Headbob Settings")]
		[SerializeField] private bool _headBobEnabled = true;
		[SerializeField, Range(0f, 0.1f), ShowIf(nameof(_headBobEnabled))] private float _amplitude = 0.015f;
		[SerializeField, Range(0f, 30f), ShowIf(nameof(_headBobEnabled))] private float _frequency = 10f;
		[SerializeField, ShowIf(nameof(_headBobEnabled))] private float _toggleSpeed = 3f;
		[SerializeField, ShowIf(nameof(_headBobEnabled))] private float _backSpeed = 1f;

		[Header("FOVKick Settings")]
		[SerializeField] private bool _fovKickEnabled = true;
		[SerializeField, Range(1f, 179f), ShowIf(nameof(_fovKickEnabled))] private float _fieldOfView = 65f;
		[SerializeField, Range(1f, 30f), ShowIf(nameof(_fovKickEnabled))] private float _fovKickSpeed = 10f;
		[SerializeField, Range(0f, 30f), ShowIf(nameof(_fovKickEnabled))] private float _fovKickfrequency = 12f;

		[Header("Crouch Settings")]
		[SerializeField] private bool _crouchEnabled = true;
		[SerializeField, Range(0f, 10f), ShowIf(nameof(_crouchEnabled))] private float _crouchSpeed = 1.8f;
		[SerializeField, ShowIf(nameof(_crouchEnabled))] private float _crouchHeight = 1f;
		[SerializeField, ShowIf(nameof(_crouchEnabled))] private float _crouchTransitionSpeed = 2f;

		[Header("Interactable Settings")]
		[SerializeField] private bool _interactEnabled = true;

		public bool InteractEnabled => _interactEnabled;
		public bool FootStepSoundsEnabled => _footStepSoundsEnabled;
		public bool RandomPitchSoundEnabled => _randomPitchSoundEnabled;
		public bool RunEnabled => _runEnabled;
		public bool StaminaEnabled => _staminaEnabled;
		public bool JumpEnabled => _jumpEnabled;
		public bool HeadBobEnabled => _headBobEnabled;
		public bool FovKickEnabled => _fovKickEnabled;
		public bool CrouchEnabled => _crouchEnabled;

		public float PlayerWalkSpeed => _playerWalkSpeed;
		public float MinRotateY => _minRotateY;
		public float MaxRotateY => _maxRotateY;
		public float FootStepSoundsDelay => _footStepSoundsDelay;
		public float MinMoveFootStepMagnitude => _minMoveFootStepMagnitude;
		public float DelayFootStepSoundsOnRun => _delayFootStepSoundsOnRun;
		public float RunSpeed => _runSpeed;
		public float StaminaCount => _staminaCount;
		public float StaminaCost => _staminaCost;
		public float StaminaDelayRegeneration => _staminaDelayRegeneration;
		public float RegenerationConst => _regenerationConst;
		public float JumpSpeed => _jumpSpeed;
		public float GravityDownForce => _gravityDownForce;
		public float Amplitude => _amplitude;
		public float Frequency => _frequency;
		public float ToggleSpeed => _toggleSpeed;
		public float BackSpeed => _backSpeed;
		public float FieldOfView => _fieldOfView;
		public float FovKickSpeed => _fovKickSpeed;
		public float FovKickfrequency => _fovKickfrequency;
		public float CrouchSpeed => _crouchSpeed;
		public float CrouchHeight => _crouchHeight;
		public float CrouchTransitionSpeed => _crouchTransitionSpeed;

		public Vector2 RandomPitchRange => _randomPitchRange;
		public List<AssetReferenceT<AudioClip>> FootStepClipReferences => _footStepClipReferences;
	}
}
