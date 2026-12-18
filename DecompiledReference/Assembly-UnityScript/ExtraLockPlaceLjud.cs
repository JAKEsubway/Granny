using System;
using UnityEngine;

[Serializable]
public class ExtraLockPlaceLjud : MonoBehaviour
{
	public AudioClip lockPlaced;

	public virtual void Start()
	{
		AudioSource.PlayClipAtPoint(lockPlaced, transform.position);
	}

	public virtual void Main()
	{
	}
}
