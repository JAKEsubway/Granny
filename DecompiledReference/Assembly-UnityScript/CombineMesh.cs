using System;
using UnityEngine;

[Serializable]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class CombineMesh : MonoBehaviour
{
	public virtual void Start()
	{
		MeshFilter[] componentsInChildren = GetComponentsInChildren<MeshFilter>();
		CombineInstance[] array = new CombineInstance[componentsInChildren.Length];
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			array[i].mesh = componentsInChildren[i].sharedMesh;
			array[i].transform = componentsInChildren[i].transform.localToWorldMatrix;
			componentsInChildren[i].gameObject.SetActive(value: false);
		}
		((MeshFilter)transform.GetComponent(typeof(MeshFilter))).mesh = new Mesh();
		((MeshFilter)transform.GetComponent(typeof(MeshFilter))).mesh.CombineMeshes(array);
		transform.localPosition = new Vector3(0f, 0f, 0f);
		gameObject.AddComponent(typeof(MeshCollider));
		transform.gameObject.SetActive(value: true);
	}

	public virtual void Main()
	{
	}
}
