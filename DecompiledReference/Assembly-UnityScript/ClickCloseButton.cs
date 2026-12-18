using System;
using UnityEngine;

[Serializable]
public class ClickCloseButton : MonoBehaviour
{
	public GameObject OptionsMenu;

	public GameObject MenuButtons;

	public GameObject ljudHolder;

	public virtual void Update()
	{
		int i = 0;
		Touch[] touches = Input.touches;
		for (int length = touches.Length; i < length; i++)
		{
			if (touches[i].phase == TouchPhase.Began && GetComponent<GUITexture>().HitTest(touches[i].position))
			{
				OptionsMenu.SetActive(value: false);
				MenuButtons.SetActive(value: true);
				((ButtonClicks)ljudHolder.GetComponent(typeof(ButtonClicks))).clickButton();
			}
		}
	}

	public virtual void Main()
	{
	}
}
