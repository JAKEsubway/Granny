using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class GrannySounds : MonoBehaviour
{
	public AudioClip[] Glaugh;

	public virtual void Start()
	{
	}

	public virtual void startGrannySound()
	{
		GetComponent<AudioSource>().clip = Glaugh[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)Glaugh))];
		GetComponent<AudioSource>().Play();
	}

	public virtual void Main()
	{
	}
}
