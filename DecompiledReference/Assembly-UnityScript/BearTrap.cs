using System;
using UnityEngine;

[Serializable]
public class BearTrap : MonoBehaviour
{
	public bool beartrapOn;

	public GameObject Granny;

	public Transform spawnObject;

	public GameObject joystick;

	public AudioClip ObjectLjud;

	public AudioClip BeartrapOnFloor;

	public GameObject footstepScriptHolder;

	public GameObject player;

	public GameObject playerHead;

	public GameObject GrannyEye;

	public GameObject crawlButtonParent;

	public GameObject crawlButton;

	public float timer;

	public bool timerStart;

	public bool playerStuck;

	public GameObject gameController;

	public BearTrap()
	{
		timer = 120f;
	}

	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
		gameController = GameObject.Find("GameController");
		timerStart = true;
	}

	public virtual void FixedUpdate()
	{
		joystick = GameObject.Find("JoystickParent");
		footstepScriptHolder = GameObject.Find("Main Camera");
		player = GameObject.Find("Player");
		playerHead = GameObject.Find("CameraShakeAnim");
		GrannyEye = GameObject.Find("GrannyEyes");
		crawlButtonParent = GameObject.Find("CrouchButtonParent");
		crawlButton = GameObject.Find("PlayerHukarSigButton");
		if (timerStart && !playerStuck)
		{
			timer -= Time.deltaTime;
			if (!(timer >= 0f))
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player" && timerStart && !beartrapOn)
		{
			beartrapOn = true;
			playerStuck = true;
			((Rigidbody)this.gameObject.GetComponent(typeof(Rigidbody))).isKinematic = true;
			this.gameObject.GetComponent<Animation>().Play("Beartrap");
			GetComponent<AudioSource>().PlayOneShot(ObjectLjud);
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).timerSearch = 0f;
			((Footsteps)footstepScriptHolder.GetComponent(typeof(Footsteps))).stopwalk();
			player.GetComponent<CharacterController>().height = 2.31f;
			playerHead.transform.transform.localPosition = new Vector3(0f, -0.786f, 0f);
			((EnemyEye)GrannyEye.GetComponent(typeof(EnemyEye))).seeRange = 200f;
			((playerCrawl)crawlButton.GetComponent(typeof(playerCrawl))).PlayerHukarSig = false;
			((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).forwardSpeed = 0f;
			((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).backwardSpeed = 0f;
			((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).sidestepSpeed = 0f;
			joystick.SetActive(value: false);
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = true;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = false;
			((EnemyAIGranny)Granny.GetComponent(typeof(EnemyAIGranny))).GrannySearching = false;
			crawlButtonParent.SetActive(value: false);
			if ((bool)GameObject.Find("TempNavObjects(Clone)"))
			{
				GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
				GameObject gameObject = UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation) as GameObject;
			}
			else if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
			}
			else
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(spawnObject, transform.position, transform.rotation) as GameObject;
			}
			((playerInBeartrap)gameController.GetComponent(typeof(playerInBeartrap))).playerStuck();
			this.gameObject.transform.tag = "BearTrapActivated";
		}
		if (other.gameObject.tag == "golv")
		{
			GetComponent<AudioSource>().PlayOneShot(BeartrapOnFloor);
		}
	}

	public virtual void Main()
	{
	}
}
