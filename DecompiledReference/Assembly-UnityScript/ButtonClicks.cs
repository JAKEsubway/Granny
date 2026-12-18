using System;
using UnityEngine;

[Serializable]
public class ButtonClicks : MonoBehaviour
{
	public AudioClip buttonclick;

	public virtual void clickButton()
	{
		AudioSource.PlayClipAtPoint(buttonclick, transform.position);
	}

	public virtual void Main()
	{
	}
}
