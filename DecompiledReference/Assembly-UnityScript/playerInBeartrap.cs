using System;
using UnityEngine;

[Serializable]
public class playerInBeartrap : MonoBehaviour
{
	public GUITexture bloodScreen;

	public GUITexture bloodScreenHit;

	public GameObject bloodScreenTexture;

	public GameObject bloodScreenHitTexture;

	public bool bloodON;

	public bool bloodHitON;

	public virtual void Update()
	{
		if (bloodON)
		{
			float a = bloodScreen.color.a - 0.02f * Time.deltaTime;
			Color color = bloodScreen.color;
			float num = (color.a = a);
			Color color2 = (bloodScreen.color = color);
			if (!(bloodScreen.color.a >= 0.02f))
			{
				bloodON = false;
				bloodScreenTexture.SetActive(value: false);
			}
		}
		if (bloodHitON)
		{
			float a2 = bloodScreenHit.color.a - 0.08f * Time.deltaTime;
			Color color4 = bloodScreenHit.color;
			float num2 = (color4.a = a2);
			Color color5 = (bloodScreenHit.color = color4);
			if (!(bloodScreenHit.color.a >= 0.02f))
			{
				bloodHitON = false;
				bloodScreenHitTexture.SetActive(value: false);
			}
		}
	}

	public virtual void playerStuck()
	{
		bloodON = true;
		bloodScreenTexture.SetActive(value: true);
		float a = 0.5f;
		Color color = bloodScreen.color;
		float num = (color.a = a);
		Color color2 = (bloodScreen.color = color);
	}

	public virtual void playerHit()
	{
		bloodHitON = true;
		bloodScreenHitTexture.SetActive(value: true);
		float a = 0.5f;
		Color color = bloodScreenHit.color;
		float num = (color.a = a);
		Color color2 = (bloodScreenHit.color = color);
	}

	public virtual void Main()
	{
	}
}
