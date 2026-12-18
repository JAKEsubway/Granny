using System;
using UnityEngine;

[Serializable]
public class doorSlide : MonoBehaviour
{
	public bool plattaTryck;

	public bool maxH;

	public bool maxV;

	public AudioClip slidingDoor;

	public bool stopsound;

	public bool startsound;

	public virtual void Start()
	{
		float x = 20.60735f;
		Vector3 position = gameObject.transform.position;
		float num = (position.x = x);
		Vector3 vector = (gameObject.transform.position = position);
	}

	public virtual void Update()
	{
		if (plattaTryck)
		{
			if (!maxH)
			{
				float x = gameObject.transform.position.x - 3f * Time.deltaTime;
				Vector3 position = gameObject.transform.position;
				float num = (position.x = x);
				Vector3 vector = (gameObject.transform.position = position);
			}
		}
		else if (!plattaTryck && !maxV)
		{
			float x2 = gameObject.transform.position.x - -3f * Time.deltaTime;
			Vector3 position2 = gameObject.transform.position;
			float num2 = (position2.x = x2);
			Vector3 vector3 = (gameObject.transform.position = position2);
		}
		if (!(gameObject.transform.position.x > 16.31f))
		{
			maxH = true;
			StopSound();
		}
		else if (!(gameObject.transform.position.x <= 16.31f) && !(gameObject.transform.position.x >= 20.60735f))
		{
			stopsound = false;
			maxH = false;
		}
		if (!(gameObject.transform.position.x < 20.60735f))
		{
			maxV = true;
			StopSound();
		}
		else if (!(gameObject.transform.position.x >= 20.60735f) && !(gameObject.transform.position.x <= 16.31f))
		{
			stopsound = false;
			maxV = false;
		}
	}

	public virtual void StartSound()
	{
		GetComponent<AudioSource>().Play();
		startsound = true;
	}

	public virtual void StopSound()
	{
		if (!stopsound)
		{
			stopsound = true;
			GetComponent<AudioSource>().Stop();
		}
	}

	public virtual void Main()
	{
	}
}
