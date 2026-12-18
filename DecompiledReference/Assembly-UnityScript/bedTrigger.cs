using System;
using UnityEngine;

[Serializable]
public class bedTrigger : MonoBehaviour
{
	public GameObject button;

	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			button.SetActive(value: true);
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			button.SetActive(value: false);
		}
	}

	public virtual void Main()
	{
	}
}
