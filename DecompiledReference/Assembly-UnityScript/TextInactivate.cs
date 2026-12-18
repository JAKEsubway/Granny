using System;
using UnityEngine;

[Serializable]
public class TextInactivate : MonoBehaviour
{
	public bool travelDown;

	public float timer;

	public TextInactivate()
	{
		timer = 3f;
	}

	public virtual void Start()
	{
		float y = 14.15f;
		Vector3 localPosition = transform.localPosition;
		float num = (localPosition.y = y);
		Vector3 vector = (transform.localPosition = localPosition);
		travelDown = true;
	}

	public virtual void Update()
	{
		if (travelDown)
		{
			timer -= Time.deltaTime;
			float y = transform.localPosition.y - 0.001f;
			Vector3 localPosition = transform.localPosition;
			float num = (localPosition.y = y);
			Vector3 vector = (transform.localPosition = localPosition);
		}
		if (!(timer >= 0f))
		{
			travelDown = false;
			timer = 3f;
			float y2 = 14.15f;
			Vector3 localPosition2 = transform.localPosition;
			float num2 = (localPosition2.y = y2);
			Vector3 vector3 = (transform.localPosition = localPosition2);
			gameObject.SetActive(value: false);
		}
	}

	public virtual void Main()
	{
	}
}
