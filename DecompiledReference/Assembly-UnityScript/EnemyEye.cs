using System;
using UnityEngine;

[Serializable]
public class EnemyEye : MonoBehaviour
{
	public Transform myTransform;

	public Transform target;

	public Camera cam;

	public GameObject granny;

	public float seeRange;

	public virtual void Start()
	{
		cam = GetComponent<Camera>();
	}

	public virtual void FixedUpdate()
	{
		Vector3 vector = cam.WorldToViewportPoint(target.position);
		float sqrMagnitude = (target.position - myTransform.position).sqrMagnitude;
		RaycastHit hitInfo = default;
		if (!Physics.Linecast(myTransform.position, target.position, out hitInfo))
		{
			return;
		}
		if (hitInfo.collider.gameObject.name == target.name)
		{
			if (!(sqrMagnitude >= seeRange))
			{
				if (!(vector.z <= 0f) && !(vector.x <= 0f) && !(vector.x >= 1f) && !(vector.y <= 0f) && !(vector.y >= 1f))
				{
					((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).seePlayer = true;
				}
				else
				{
					((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).seePlayer = false;
				}
			}
		}
		else
		{
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).seePlayer = false;
		}
	}

	public virtual void Main()
	{
	}
}
