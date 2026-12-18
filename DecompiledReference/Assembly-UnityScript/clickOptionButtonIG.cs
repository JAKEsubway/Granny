using System;
using UnityEngine;

[Serializable]
public class clickOptionButtonIG : MonoBehaviour
{
	public GameObject optionMenu;

	public GameObject optionButton;

	public GameObject joystick;

	public GameObject crouchButton;

	public GameObject bedButtons;

	public GameObject soundHolder;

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
				Time.timeScale = 0f;
				optionMenu.SetActive(value: true);
				optionButton.SetActive(value: false);
				joystick.SetActive(value: false);
				crouchButton.SetActive(value: false);
				bedButtons.SetActive(value: false);
				((backgroundSound)soundHolder.GetComponent(typeof(backgroundSound))).buttonClick();
			}
		}
	}

	public virtual void Main()
	{
	}
}
