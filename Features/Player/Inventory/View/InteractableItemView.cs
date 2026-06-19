using TMPro;
using UnityEngine;

namespace EFK2.Features.Player.Inventory.View
{
	public class InteractableItemView : MonoBehaviour
	{
		[SerializeField] private TMP_Text _textField;

		[SerializeField] private float _maxVisibleDistance = 2.0f;
		[SerializeField] private float _fadeEndDistance = 3.0f;

		private Camera _playerCamera;
		private Vector3 _worldPosition;
		private Vector3 _offset;

		private void LateUpdate()
		{
			transform.position = _playerCamera.WorldToScreenPoint(_worldPosition + _offset);
		}

		public void Initialize(Camera playerCamera, Vector3 offset)
		{
			_playerCamera = playerCamera;
			_offset = offset;
			var initialColor = _textField.color;
			initialColor.a = 0f;
			_textField.color = initialColor;
		}

		public void SetText(string text)
		{
			_textField.text = text;
		}

		public void UpdateVisuals(Vector3 worldAnchor, float distance)
		{
			_worldPosition = worldAnchor;

			Vector3 directionToObject = worldAnchor - _playerCamera.transform.position;

			float dotProduct = Vector3.Dot(_playerCamera.transform.forward, directionToObject);

			float targetOpacity = 0f;

			if (dotProduct > 0 && distance < _fadeEndDistance)
			{
				targetOpacity = Mathf.InverseLerp(_fadeEndDistance, _maxVisibleDistance, distance);
			}

			Color color = _textField.color;
			color.a = Mathf.Lerp(color.a, targetOpacity, Time.deltaTime * 10f);
			_textField.color = color;
		}
	}
}