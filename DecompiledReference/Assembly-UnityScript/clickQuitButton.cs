using System;
using UnityEngine;

[Serializable]
public class clickQuitButton : MonoBehaviour
{
	public GameObject ljudHolder;

	public bool buttonPressed;

	public bool buttonsounds;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (Input.touchCount > 0)
		{
			Vector2 position = Input.GetTouch(0).position;
			if (GetComponent<GUITexture>().HitTest(position))
			{
				buttonPressed = true;
				transform.localPosition = new Vector3(-0.25f, -0.3f, 2f);
				if (!buttonsounds)
				{
					buttonsounds = true;
					((ButtonClicks)ljudHolder.GetComponent(typeof(ButtonClicks))).clickButton();
				}
			}
			else
			{
				transform.localPosition = new Vector3(-0.28f, -0.3f, 2f);
				buttonsounds = false;
				buttonPressed = false;
			}
		}
		else if (buttonPressed)
		{
			transform.localPosition = new Vector3(-0.28f, -0.3f, 2f);
			buttonPressed = false;
			buttonsounds = false;
			Application.Quit();
		}
	}

	public virtual void Main()
	{
	}
}
