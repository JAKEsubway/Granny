using System;
using UnityEngine;

[Serializable]
public class openDoors : MonoBehaviour
{
	public int layerMask;

	public GameObject openDoorButton;

	public GameObject removeBTButton;

	public bool resetBTbutton;

	public GameObject doorRay;

	public bool openTheDoor;

	public bool playerTaken;

	public bool removeBeartrap;

	public GameObject footstepScriptHolder;

	public GameObject player;

	public GameObject joystick;

	public AudioClip doorLocked;

	public AudioClip microDoor;

	public bool playSound;

	public openDoors()
	{
		layerMask = 256;
	}

	public virtual void Start()
	{
		layerMask = ~layerMask;
	}

	public virtual void Update()
	{
		RaycastHit hitInfo = default;
		Vector3 direction = doorRay.transform.TransformDirection(Vector3.forward);
		if (!playerTaken)
		{
			if (Physics.Raycast(doorRay.transform.position, direction, out hitInfo, 4f, layerMask))
			{
				if (hitInfo.collider.gameObject.tag == "innerdoorClosed")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("InnerdoorOpen");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "innerdoorOpen")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("InnerdoorClose");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "innerdoorLocked")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor && !playSound)
					{
						playSound = true;
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("InnerdoorLocked");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "smalldoorClosed")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("SmallDoorOpen");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "smalldoorOpen")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("SmallDoorClose");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "vitrindoorRclosed")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("VitrindoorHallOpen");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "vitrindoorRopen")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("VitrindoorHallClose");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "vitrindoorLclosed")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("VitrindoorHallLOpen");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "vitrindoorLopen")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("VitrindoorHallLClose");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "vitrindoorVRLclosed")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("VitrindoorVRLOpen");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "vitrindoorVRLopen")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("VitrindoorVRLClose");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "vitrindoorVRRclosed")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("VitrindoorVRROpen");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "vitrindoorVRRopen")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("VitrindoorVRRClose");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "kylClosed")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("KylOpen");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "kylOpen")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("KylClose");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "kitchenDoor1Closed")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("KitchenDoor1Open");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "kitchenDoor1Open")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("KitchenDoor1Close");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "kitchenDoor2Closed")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("KitchenDoor2Open");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "kitchenDoor2Open")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("KitchenDoor2Close");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "loda1Closed")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("Loda1Open");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "loda1Open")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("Loda1Close");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "loda2Closed")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("Loda2Open");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "loda2Open")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						openTheDoor = false;
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("Loda2Close");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "garde1Closed")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("Garde1Open");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "garde1Open")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("Garde1Close");
					}
				}
				else if (hitInfo.collider.gameObject.tag == "microdoor")
				{
					openDoorButton.SetActive(value: true);
					if (openTheDoor)
					{
						hitInfo.collider.gameObject.GetComponent<Animation>().Play("MicroDoorOpen");
						hitInfo.collider.gameObject.tag = "Untagged";
						GetComponent<AudioSource>().PlayOneShot(microDoor);
					}
				}
				else if (hitInfo.collider.gameObject.tag == "Untagged")
				{
					openDoorButton.SetActive(value: false);
					openTheDoor = false;
				}
			}
			else
			{
				openDoorButton.SetActive(value: false);
				openTheDoor = false;
			}
		}
		else
		{
			openDoorButton.SetActive(value: false);
		}
	}

	public virtual void Main()
	{
	}
}
