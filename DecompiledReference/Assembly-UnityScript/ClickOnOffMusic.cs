using System;
using UnityEngine;

[Serializable]
public class ClickOnOffMusic : MonoBehaviour
{
	public bool musicOnOff;

	public GUITexture OnOffButton;

	public Texture OnTexture;

	public Texture OffTexture;

	public GameObject musicOnOffHolder;

	public GameObject ljudHolder;

	public ClickOnOffMusic()
	{
		musicOnOff = true;
	}

	public virtual void Start()
	{
		OnOffButton.texture = OnTexture;
		if (PlayerPrefs.GetInt("musikOnOff") == 0)
		{
			OnOffButton.texture = OnTexture;
		}
		else if (PlayerPrefs.GetInt("musikOnOff") == 1)
		{
			OnOffButton.texture = OffTexture;
		}
	}

	public virtual void Update()
	{
		int i = 0;
		Touch[] touches = Input.touches;
		for (int num = touches.Length; i < num; i++)
		{
			if (touches[i].phase == TouchPhase.Began && GetComponent<GUITexture>().HitTest(touches[i].position))
			{
				if (musicOnOff)
				{
					musicOnOff = false;
					OnOffButton.texture = OffTexture;
					((stopMusik)musicOnOffHolder.GetComponent(typeof(stopMusik))).turnOff();
				}
				else if (!musicOnOff)
				{
					musicOnOff = true;
					OnOffButton.texture = OnTexture;
					((stopMusik)musicOnOffHolder.GetComponent(typeof(stopMusik))).turnOn();
				}
			}
		}
	}

	public virtual void Main()
	{
	}

	private void OnGUI()
	{
		if (GUI.Button(new Rect((float)Screen.width / 10f, (float)Screen.height - (float)Screen.height / 4f, (float)Screen.width / 10f, (float)Screen.height / 7f), "You are on\nPreset " + PlayerPrefs.GetInt("randomNR")))
		{
			if (PlayerPrefs.GetInt("randomNR") != 4)
			{
				PlayerPrefs.SetInt("randomNR", PlayerPrefs.GetInt("randomNR") + 1);
			}
			else
			{
				PlayerPrefs.SetInt("randomNR", 1);
			}
		}
	}
}
