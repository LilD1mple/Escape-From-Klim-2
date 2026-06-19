using System;
using UnityEngine;

namespace EFK2.Features.Player.Inventory.Items
{
	[Serializable]
	public struct ItemHandData
	{
		public Vector3 localPosition;
		public Vector3 localRotation;
		public Vector3 localScale;

		public Vector3 startScale;

		public float throwItemForce;
	}
}
