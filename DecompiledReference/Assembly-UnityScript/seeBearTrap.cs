using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class seeBearTrap : MonoBehaviour
{
	public int layerMask;

	public GUITexture button;

	public Image removeBar;

	public GameObject SeeRay;

	public bool destroyTrap;

	public bool playerTaken;

	public GameObject player;

	public GameObject joystick;

	public GameObject crawlButton;

	public AudioClip removeBeartrapSound;

	public seeBearTrap()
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
		Vector3 direction = SeeRay.transform.TransformDirection(Vector3.forward);
		if (playerTaken)
		{
			return;
		}
		if (Physics.Raycast(SeeRay.transform.position, direction, out hitInfo, 5f, layerMask))
		{
			if (hitInfo.collider.gameObject.tag == "BearTrapActivated")
			{
				button.enabled = true;
				((removeBeartrap)button.GetComponent(typeof(removeBeartrap))).seeTrap = true;
				if (!destroyTrap)
				{
					return;
				}
				removeBar.fillAmount += 0.5f * Time.deltaTime;
				if (removeBar.fillAmount == 1f)
				{
					removeBar.fillAmount = 0f;
					if (hitInfo.collider.gameObject.tag == "BearTrapActivated")
					{
						UnityEngine.Object.Destroy(hitInfo.collider.gameObject);
						((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).forwardSpeed = 5f;
						((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).backwardSpeed = 4f;
						((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).sidestepSpeed = 5f;
						joystick.SetActive(value: true);
						crawlButton.SetActive(value: true);
						((removeBeartrap)button.GetComponent(typeof(removeBeartrap))).seeTrap = false;
						button.enabled = false;
						destroyTrap = false;
						GetComponent<AudioSource>().PlayOneShot(removeBeartrapSound);
					}
				}
			}
			else if (hitInfo.collider.gameObject.tag == "golv")
			{
				((removeBeartrap)button.GetComponent(typeof(removeBeartrap))).seeTrap = false;
				button.enabled = false;
				destroyTrap = false;
			}
		}
		else
		{
			((removeBeartrap)button.GetComponent(typeof(removeBeartrap))).seeTrap = false;
			button.enabled = false;
			destroyTrap = false;
		}
	}

	public virtual void Main()
	{
	}
}
