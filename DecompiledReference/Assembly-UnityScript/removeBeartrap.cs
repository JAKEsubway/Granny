using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class removeBeartrap : MonoBehaviour
{
	public int layerMask;

	public Image removeBar;

	public bool PressButton;

	public GameObject rayHolder;

	public bool seeTrap;

	public bool playerTaken;

	public removeBeartrap()
	{
		layerMask = 256;
	}

	public virtual void Start()
	{
		removeBar.fillAmount = 0f;
	}

	public virtual void Update()
	{
		if (playerTaken)
		{
			return;
		}
		if (seeTrap)
		{
			int i = 0;
			Touch[] touches = Input.touches;
			for (int length = touches.Length; i < length; i++)
			{
				if (touches[i].phase == TouchPhase.Stationary && GetComponent<GUITexture>().HitTest(touches[i].position))
				{
					PressButton = true;
					((seeBearTrap)rayHolder.GetComponent(typeof(seeBearTrap))).destroyTrap = true;
				}
				else if (touches[i].phase == TouchPhase.Ended && GetComponent<GUITexture>().HitTest(touches[i].position))
				{
					PressButton = false;
					((seeBearTrap)rayHolder.GetComponent(typeof(seeBearTrap))).destroyTrap = false;
				}
			}
			if (!PressButton)
			{
				removeBar.fillAmount -= 1f * Time.deltaTime;
				((seeBearTrap)rayHolder.GetComponent(typeof(seeBearTrap))).destroyTrap = false;
			}
		}
		else
		{
			removeBar.fillAmount = 0f;
			((seeBearTrap)rayHolder.GetComponent(typeof(seeBearTrap))).destroyTrap = false;
		}
	}

	public virtual void Main()
	{
	}
}
