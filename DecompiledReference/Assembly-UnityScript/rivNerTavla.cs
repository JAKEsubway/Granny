using System;
using UnityEngine;

[Serializable]
public class rivNerTavla : MonoBehaviour
{
	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((Rigidbody)gameObject.GetComponent(typeof(Rigidbody))).isKinematic = false;
		}
	}

	public virtual void Main()
	{
	}
}
