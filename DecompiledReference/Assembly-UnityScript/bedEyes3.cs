using System;
using UnityEngine;

[Serializable]
public class bedEyes3 : MonoBehaviour
{
	public bool lookAtGranny;

	public Transform granny;

	public float speed;

	public MonoBehaviour playerStopscript;

	public GameObject playerStop;

	public virtual void Start()
	{
		transform.localEulerAngles = new Vector3(0f, 270f, 0f);
		playerStop = GameObject.Find("BedCam3");
		playerStopscript = (MonoBehaviour)playerStop.GetComponent("CameraFollowExample");
	}

	public virtual void Update()
	{
		if (lookAtGranny)
		{
			faceGrannyBed();
			playerStopscript.enabled = false;
		}
	}

	public virtual void faceGrannyBed()
	{
		Vector3 target = granny.position - transform.position;
		float maxRadiansDelta = speed * Time.deltaTime;
		Vector3 vector = Vector3.RotateTowards(transform.forward, target, maxRadiansDelta, 0f);
		Debug.DrawRay(transform.position, vector, Color.red);
		transform.rotation = Quaternion.LookRotation(vector);
	}

	public virtual void Main()
	{
	}
}
