using UnityEngine;

namespace EFK2.Tools.Debugging
{
	public class ColliderDrawer : MonoBehaviour
	{
		private Mesh _sphereMesh;
		private Mesh _capsuleMesh;
		private Mesh _cubeMesh;

		[SerializeField]
		private Material _colliderMaterial;

		private Collider[] _colliders;

		private KeyCode _renderKey = KeyCode.L;

		private bool _render = false;

		private void Awake()
		{
			var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
			_cubeMesh = cube.GetComponent<MeshFilter>().sharedMesh;

			var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			_sphereMesh = sphere.GetComponent<MeshFilter>().sharedMesh;

			var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
			_capsuleMesh = capsule.GetComponent<MeshFilter>().sharedMesh;

			if (Application.isPlaying)
			{
				Destroy(sphere);
				Destroy(cube);
				Destroy(capsule);
			}
			else
			{
				DestroyImmediate(sphere);
				DestroyImmediate(cube);
				DestroyImmediate(capsule);
			}
		}

		private void Update()
		{
			if (Input.GetKeyDown(_renderKey))
			{
				_render = !_render;

				_colliders = FindObjectsOfType<Collider>();
			}

			if (_render)
				RenderColliders();
		}

		private void RenderColliders()
		{
			foreach (var collider in _colliders)
			{
				Mesh mesh;
				var colliderTransform = collider.transform;
				var matrix = colliderTransform.localToWorldMatrix;

				switch (collider)
				{
					case BoxCollider boxCollider:
						{
							mesh = _cubeMesh;
							matrix *= Matrix4x4.TRS(boxCollider.center, Quaternion.identity, boxCollider.size);
							break;
						}

					case SphereCollider sphereCollider:
						{
							mesh = _sphereMesh;
							var lossyScale = colliderTransform.lossyScale;
							matrix = Matrix4x4.TRS(colliderTransform.position, colliderTransform.rotation, Vector3.one * Mathf.Max(lossyScale.x, lossyScale.y, lossyScale.z)) * Matrix4x4.TRS(sphereCollider.center, Quaternion.identity, 2 * sphereCollider.radius * Vector3.one);
							break;
						}

					case MeshCollider meshCollider:
						{
							mesh = meshCollider.sharedMesh;
							break;
						}

					case CapsuleCollider capsuleCollider:
						{
							mesh = _capsuleMesh;
							var radius = capsuleCollider.radius * 2;
							var height = capsuleCollider.height > radius ? capsuleCollider.height : radius;
							height *= 0.5f;
							var size = new Vector3(radius, height, radius);
							var rotation = capsuleCollider.direction switch
							{
								0 => Quaternion.Euler(0, 0, 90),
								1 => Quaternion.identity,
								2 => Quaternion.Euler(90, 0, 0)
							};
							matrix *= Matrix4x4.TRS(capsuleCollider.center, rotation, size);
							break;
						}

					default:
						continue;
				}

				Graphics.DrawMesh(mesh, matrix, _colliderMaterial, 0);
			}
		}
	}
}