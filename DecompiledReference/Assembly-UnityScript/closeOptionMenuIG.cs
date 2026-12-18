using System;
using UnityEngine;

[Serializable]
public class closeOptionMenuIG : MonoBehaviour
{
	public GameObject optionMenu;

	public GameObject optionButton;

	public GameObject joystick;

	public GameObject crouchButton;

	public GameObject bedButtons;

	public GameObject savedValue;

	public GameObject soundHolder;

	public virtual void Start()
	{
		saveSensitivityData saveSensitivityData2 = (saveSensitivityData)savedValue.GetComponent(typeof(saveSensitivityData));
	}

	public virtual void Update()
	{
		int i = 0;
		Touch[] touches = Input.touches;
		for (int length = touches.Length; i < length; i++)
		{
			if (touches[i].phase == TouchPhase.Ended && GetComponent<GUITexture>().HitTest(touches[i].position))
			{
				saveSensitivityData saveSensitivityData2 = (saveSensitivityData)savedValue.GetComponent(typeof(saveSensitivityData));
				Time.timeScale = 1f;
				optionMenu.SetActive(value: false);
				optionButton.SetActive(value: true);
				joystick.SetActive(value: true);
				crouchButton.SetActive(value: true);
				bedButtons.SetActive(value: true);
				PlayerPrefs.SetInt("slideData", (int)saveSensitivityData2.sliderValue);
				((backgroundSound)soundHolder.GetComponent(typeof(backgroundSound))).buttonClick();
			}
		}
	}

	public virtual void Main()
	{
	}
}
