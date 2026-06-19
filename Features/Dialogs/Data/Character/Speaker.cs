using UnityEngine;
using UnityEngine.AddressableAssets;

namespace EFK2.Features.Dialogs.Data.Character
{
	[CreateAssetMenu(fileName = "NewSpeaker", menuName = "Game/Dialogs/Speaker")]
	public class Speaker : ScriptableObject
	{
		[SerializeField] private string _speakerName = "Клим";
		[SerializeField] private AssetReferenceSprite _speakerSpriteReference;
		[SerializeField] private Color _textColor = Color.blue;

		public string SpeakerName => _speakerName;
		public AssetReferenceSprite SpeakerSpriteReference => _speakerSpriteReference;
		public Color TextColor => _textColor;
	}
}
