using System;
using UnityEngine;

[Serializable]
public class ClickPlayButton : MonoBehaviour
{
	public GameObject LoadingScreen;

	public GameObject allButtons;

	public GameObject ljudHolder;

	private bool buttonPressed;

	private bool buttonsounds;

	public virtual void Start()
	{
		PlayerPrefs.SetInt("ADSon", 1);
		PlayerPrefs.SetInt("randomNR", PlayerPrefs.GetInt("randomNR") - 1);
		if ((float)PlayerPrefs.GetInt("randomNR") <= 0f)
		{
			PlayerPrefs.SetInt("randomNR", 4);
		}
	}

	public virtual void Update()
	{
		if (Input.touchCount > 0)
		{
			Vector2 position = Input.GetTouch(0).position;
			if (GetComponent<GUITexture>().HitTest(position))
			{
				buttonPressed = true;
				transform.localPosition = new Vector3(-0.25f, 0.15f, 2f);
				if (!buttonsounds)
				{
					buttonsounds = true;
					((ButtonClicks)ljudHolder.GetComponent(typeof(ButtonClicks))).clickButton();
				}
			}
			else
			{
				transform.localPosition = new Vector3(-0.28f, 0.15f, 2f);
				buttonPressed = false;
				buttonsounds = false;
			}
		}
		else if (buttonPressed)
		{
			transform.localPosition = new Vector3(-0.28f, 0.15f, 2f);
			buttonPressed = false;
			LoadingScreen.SetActive(value: true);
			allButtons.SetActive(value: false);
		}
	}

	public virtual void Main()
	{
	}
}
