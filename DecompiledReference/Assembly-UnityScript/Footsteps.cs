using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Footsteps : MonoBehaviour
{
	public AudioClip[] footstepConcrete;

	public bool isWalking;

	public GameObject headBob;

	public bool day2;

	public bool day3;

	public Footsteps()
	{
		isWalking = true;
	}

	public virtual void Start()
	{
		AudioSource component = GetComponent<AudioSource>();
	}

	public virtual void Update()
	{
	}

	public virtual void step()
	{
		if (isWalking)
		{
			GetComponent<AudioSource>().clip = footstepConcrete[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)footstepConcrete))];
			GetComponent<AudioSource>().Play();
		}
	}

	public virtual void walk()
	{
		if (isWalking)
		{
			if (day2)
			{
				headBob.GetComponent<Animation>().Play("HeadBobAnimation2");
			}
			else if (day3)
			{
				headBob.GetComponent<Animation>().Play("HeadBobAnimation3");
			}
			else
			{
				headBob.GetComponent<Animation>().Play("HeadBobAnimation");
			}
		}
		else if (day2)
		{
			headBob.GetComponent<Animation>().Stop("HeadBobAnimation2");
		}
		else if (day3)
		{
			headBob.GetComponent<Animation>().Stop("HeadBobAnimation3");
		}
		else
		{
			headBob.GetComponent<Animation>().Stop("HeadBobAnimation");
		}
	}

	public virtual void stopwalk()
	{
		GetComponent<AudioSource>().Stop();
		if (day2)
		{
			headBob.GetComponent<Animation>().Stop("HeadBobAnimation2");
		}
		else if (day3)
		{
			headBob.GetComponent<Animation>().Stop("HeadBobAnimation3");
		}
		else
		{
			headBob.GetComponent<Animation>().Stop("HeadBobAnimation");
		}
	}

	public virtual void Main()
	{
	}
}
