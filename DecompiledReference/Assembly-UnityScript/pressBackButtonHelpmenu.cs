using System;
using UnityEngine;

[Serializable]
public class pressBackButtonHelpmenu : MonoBehaviour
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
				HelpMenu.SetActive(value: false);
				playButton.SetActive(value: true);
				quitButton.SetActive(value: true);
				helpButton.SetActive(value: true);
			}
		}
	}

	public virtual void Main()
	{
	}
}
