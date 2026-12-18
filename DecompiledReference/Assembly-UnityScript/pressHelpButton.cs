using System;
using UnityEngine;

[Serializable]
public class pressHelpButton : MonoBehaviour
{
	public GameObject HelpMenu;

	public GameObject playButton;

	public GameObject quitButton;

	public GameObject helpButton;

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
				HelpMenu.SetActive(value: true);
				playButton.SetActive(value: false);
				quitButton.SetActive(value: false);
				helpButton.SetActive(value: false);
			}
		}
	}

	public virtual void Main()
	{
	}
}
