using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class GrannyFootstep : MonoBehaviour
{
	public AudioClip[] footstepGranny;

	public virtual void Start()
	{
		AudioSource component = GetComponent<AudioSource>();
	}

	public virtual void Update()
	{
	}

	public virtual void step()
	{
		GetComponent<AudioSource>().clip = footstepGranny[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)footstepGranny))];
		GetComponent<AudioSource>().Play();
	}

	public virtual void Main()
	{
	}
}
