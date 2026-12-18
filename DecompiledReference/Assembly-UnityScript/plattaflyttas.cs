using System;
using UnityEngine;

[Serializable]
public class plattaflyttas : MonoBehaviour
{
	public bool Upp;

	public bool H;

	public bool Ner;

	public bool V;

	public AudioClip flyttaPlatta;

	public virtual void update()
	{
	}

	public virtual void MovePlatta()
	{
		if (Upp)
		{
			float z = gameObject.transform.localPosition.z - 0.5f;
			Vector3 localPosition = gameObject.transform.localPosition;
			float num = (localPosition.z = z);
			Vector3 vector = (gameObject.transform.localPosition = localPosition);
			AudioSource.PlayClipAtPoint(flyttaPlatta, transform.position);
		}
		else if (H)
		{
			float x = gameObject.transform.localPosition.x - 0.5f;
			Vector3 localPosition2 = gameObject.transform.localPosition;
			float num2 = (localPosition2.x = x);
			Vector3 vector3 = (gameObject.transform.localPosition = localPosition2);
			AudioSource.PlayClipAtPoint(flyttaPlatta, transform.position);
		}
		else if (Ner)
		{
			float z2 = gameObject.transform.localPosition.z + 0.5f;
			Vector3 localPosition3 = gameObject.transform.localPosition;
			float num3 = (localPosition3.z = z2);
			Vector3 vector5 = (gameObject.transform.localPosition = localPosition3);
			AudioSource.PlayClipAtPoint(flyttaPlatta, transform.position);
		}
		else if (V)
		{
			float x2 = gameObject.transform.localPosition.x + 0.5f;
			Vector3 localPosition4 = gameObject.transform.localPosition;
			float num4 = (localPosition4.x = x2);
			Vector3 vector7 = (gameObject.transform.localPosition = localPosition4);
			AudioSource.PlayClipAtPoint(flyttaPlatta, transform.position);
		}
	}

	public virtual void Main()
	{
	}
}
