using System;
using UnityEngine;

[Serializable]
public class PressOptionButton : MonoBehaviour
{
	public GameObject optionMenu;

	public GameObject joystick;

	public GameObject joystickRing;

	public GameObject mapButton;

	public GameObject swordButton;

	public GameObject allapapperslappar;

	public GameObject pianoCollider;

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
				optionMenu.SetActive(value: true);
				joystick.SetActive(value: false);
				joystickRing.SetActive(value: false);
				mapButton.SetActive(value: false);
				swordButton.SetActive(value: false);
				allapapperslappar.SetActive(value: false);
				pianoCollider.SetActive(value: false);
				Time.timeScale = 0f;
			}
		}
	}

	public virtual void Main()
	{
	}
}
