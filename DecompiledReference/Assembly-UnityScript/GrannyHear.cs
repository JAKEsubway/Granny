using System;
using UnityEngine;

[Serializable]
public class GrannyHear : MonoBehaviour
{
	public GameObject Granny;

	public Transform spawnObject;

	public AudioClip PlayerLjud;

	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = true;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = false;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).GrannySearching = false;
			if ((bool)GameObject.Find("TempNavObjects(Clone)"))
			{
				GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
				GameObject gameObject = UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation) as GameObject;
				GetComponent<AudioSource>().PlayOneShot(PlayerLjud);
			}
			else if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			}
			else
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation) as GameObject;
				GetComponent<AudioSource>().PlayOneShot(PlayerLjud);
			}
		}
	}

	public virtual void Main()
	{
	}
}
