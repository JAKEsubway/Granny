using System;
using UnityEngine;

[Serializable]
public class endSound : MonoBehaviour
{
	public AudioClip playerEnd;

	public virtual void Start()
	{
	}

	public virtual void startEndSound()
	{
		AudioSource.PlayClipAtPoint(playerEnd, transform.position);
	}

	public virtual void Main()
	{
	}
}
