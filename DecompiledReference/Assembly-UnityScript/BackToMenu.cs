using System;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class BackToMenu : MonoBehaviour
{
	public GameObject savedValue;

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
				saveSensitivityData saveSensitivityData2 = (saveSensitivityData)savedValue.GetComponent(typeof(saveSensitivityData));
				PlayerPrefs.SetInt("slideData", (int)saveSensitivityData2.sliderValue);
				((backgroundSound)soundHolder.GetComponent(typeof(backgroundSound))).buttonClick();
				Time.timeScale = 1f;
				SceneManager.LoadScene("Menu");
			}
		}
	}

	public virtual void Main()
	{
	}
}
[Serializable]
public class backToMenu : MonoBehaviour
{
	public virtual void Start()
	{
		Time.timeScale = 1f;
		AudioListener.volume = 1f;
	}

	public virtual void Update()
	{
	}

	public virtual void Main()
	{
	}
}
