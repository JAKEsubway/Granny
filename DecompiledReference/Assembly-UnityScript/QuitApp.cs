using System;
using UnityEngine;

[Serializable]
public class QuitApp : MonoBehaviour
{
	public GameObject ljudHolder;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		int i = 0;
		Touch[] touches = Input.touches;
		for (int length = touches.Length; i < length; i++)
		{
			if (touches[i].phase == TouchPhase.Ended && GetComponent<GUITexture>().HitTest(touches[i].position))
			{
				((soundEffectsMenu)ljudHolder.GetComponent(typeof(soundEffectsMenu))).buttonClick();
				Application.Quit();
			}
		}
	}

	public virtual void Main()
	{
	}
}
