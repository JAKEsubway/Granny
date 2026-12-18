using System;
using UnityEngine;

[Serializable]
public class soundEffectsBeds : MonoBehaviour
{
	public AudioClip PCaught;

	public virtual void Start()
	{
	}

	public virtual void playerCaught()
	{
		AudioSource.PlayClipAtPoint(PCaught, transform.position);
	}

	public virtual void Main()
	{
	}
}
