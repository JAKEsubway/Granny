using System;
using UnityEngine;

[Serializable]
public class SeeDooropener : MonoBehaviour
{
	public GameObject yellowRay1;

	public GameObject hitDoorButton;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		RaycastHit hitInfo = default;
		Vector3 vector = yellowRay1.transform.TransformDirection(Vector3.forward);
		Debug.DrawRay(yellowRay1.transform.position, vector * 3f, Color.yellow);
		if (Physics.Raycast(yellowRay1.transform.position, vector, out hitInfo, 4f))
		{
			if (hitInfo.collider.gameObject.tag == "dooropener")
			{
				hitDoorButton.SetActive(value: true);
			}
			else if (hitInfo.collider.gameObject.tag == "Untagged")
			{
				hitDoorButton.SetActive(value: false);
			}
		}
		else
		{
			hitDoorButton.SetActive(value: false);
		}
	}

	public virtual void Main()
	{
	}
}
