using System;
using UnityEngine;

[Serializable]
public class pressOpenDoor : MonoBehaviour
{
	public GameObject doorScriptHolder;

	public virtual void Update()
	{
		int i = 0;
		Touch[] touches = Input.touches;
		for (int length = touches.Length; i < length; i++)
		{
			if (touches[i].phase == TouchPhase.Began && GetComponent<GUITexture>().HitTest(touches[i].position))
			{
				((openDoors)doorScriptHolder.GetComponent(typeof(openDoors))).openTheDoor = true;
				((openDoors)doorScriptHolder.GetComponent(typeof(openDoors))).playSound = false;
			}
		}
	}

	public virtual void Main()
	{
	}
}
