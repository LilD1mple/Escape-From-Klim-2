using UnityEngine;

namespace EFK2.Features.Dialogs.Data.Models
{
	public sealed class SpeakerModel
	{
		public SpeakerModel(string name, Sprite sprite, Color color)
		{
			Name = name;
			Sprite = sprite;
			Color = color;
		}

		public string Name { get; }
		public Sprite Sprite { get; }
		public Color Color { get; }
	}
}
