using System;
using UnityEngine;

[Serializable]
public class clickRemoveAdsButton : MonoBehaviour
{
	public GameObject ljudHolder;

	public virtual void Update()
	{
		int i = 0;
		Touch[] touches = Input.touches;
		for (int length = touches.Length; i < length; i++)
		{
			if (touches[i].phase == TouchPhase.Began && GetComponent<GUITexture>().HitTest(touches[i].position))
			{
				((ButtonClicks)ljudHolder.GetComponent(typeof(ButtonClicks))).clickButton();
			}
		}
	}

	public virtual void Main()
	{
	}
}
