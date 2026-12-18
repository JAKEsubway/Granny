using System;
using UnityEngine;

[Serializable]
public class soundEffects : MonoBehaviour
{
	public AudioClip PCaught;

	public AudioClip exitDoorOpen;

	public AudioClip playerHit;

	public AudioClip hukaSig;

	public AudioClip stand;

	public AudioClip bedNer;

	public AudioClip bedUpp;

	public virtual void Start()
	{
	}

	public virtual void playerCaught()
	{
		AudioSource.PlayClipAtPoint(PCaught, transform.position);
	}

	public virtual void openExitDoor()
	{
		AudioSource.PlayClipAtPoint(exitDoorOpen, transform.position);
	}

	public virtual void playerGetHit()
	{
		AudioSource.PlayClipAtPoint(playerHit, transform.position);
	}

	public virtual void hukarSig()
	{
		AudioSource.PlayClipAtPoint(hukaSig, transform.position);
	}

	public virtual void standUp()
	{
		AudioSource.PlayClipAtPoint(stand, transform.position);
	}

	public virtual void underBed()
	{
		AudioSource.PlayClipAtPoint(bedNer, transform.position);
	}

	public virtual void fromBed()
	{
		AudioSource.PlayClipAtPoint(bedUpp, transform.position);
	}

	public virtual void Main()
	{
	}
}
