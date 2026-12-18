using System;
using UnityEngine;

[Serializable]
public class ClickBackButton : MonoBehaviour
{
	public GameObject Menu;

	public GameObject difficultyMenu;

	public GameObject ljudHolder;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		int i = 0;
		Touch[] touches = Input.touches;
		for (int num = touches.Length; i < num; i++)
		{
			if (touches[i].phase == TouchPhase.Ended && GetComponent<GUITexture>().HitTest(touches[i].position))
			{
				((soundEffectsMenu)ljudHolder.GetComponent(typeof(soundEffectsMenu))).buttonClick();
				difficultyMenu.SetActive(value: false);
				Menu.SetActive(value: true);
			}
		}
	}

	public virtual void Main()
	{
	}
}
