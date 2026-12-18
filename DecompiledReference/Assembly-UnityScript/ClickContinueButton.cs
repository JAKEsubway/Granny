using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class ClickContinueButton : MonoBehaviour
{
	public GameObject LoadingScreen;

	public GameObject ljudHolder;

	public GameObject button;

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
				SceneManager.LoadScene("Scene");
				LoadingScreen.SetActive(value: true);
				((ButtonClicks)ljudHolder.GetComponent(typeof(ButtonClicks))).clickButton();
				button.SetActive(value: false);
			}
		}
	}

	public virtual void Main()
	{
	}
}
