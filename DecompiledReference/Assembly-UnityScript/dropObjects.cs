using System;
using UnityEngine;

[Serializable]
public class dropObjects : MonoBehaviour
{
	public GameObject handHolder;

	public virtual void Update()
	{
		int i = 0;
		Touch[] touches = Input.touches;
		for (int length = touches.Length; i < length; i++)
		{
			if (touches[i].phase == TouchPhase.Began && GetComponent<GUITexture>().HitTest(touches[i].position))
			{
				((pickUp)handHolder.GetComponent(typeof(pickUp))).dropObject = true;
			}
		}
	}

	public virtual void Main()
	{
	}
}
