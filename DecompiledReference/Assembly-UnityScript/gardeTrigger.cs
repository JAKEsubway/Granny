using System;
using UnityEngine;

[Serializable]
public class gardeTrigger : MonoBehaviour
{
	public GameObject granny;

	public GameObject grannyEye;

	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerHiding = true;
			((EnemyEye)grannyEye.GetComponent(typeof(EnemyEye))).seeRange = ((EnemyEye)grannyEye.GetComponent(typeof(EnemyEye))).seeRange - 50f;
		}
	}

	public virtual void OnTriggerExit(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerHiding = false;
			((EnemyEye)grannyEye.GetComponent(typeof(EnemyEye))).seeRange = ((EnemyEye)grannyEye.GetComponent(typeof(EnemyEye))).seeRange + 50f;
		}
	}

	public virtual void Main()
	{
	}
}
