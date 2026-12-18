using System;
using UnityEngine;

[Serializable]
public class CloseOptionButton : MonoBehaviour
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
				optionMenu.SetActive(value: false);
				joystick.SetActive(value: true);
				joystickRing.SetActive(value: true);
				mapButton.SetActive(value: true);
				swordButton.SetActive(value: true);
				allapapperslappar.SetActive(value: true);
				pianoCollider.SetActive(value: true);
				Time.timeScale = 1f;
			}
		}
	}

	public virtual void Main()
	{
	}
}
