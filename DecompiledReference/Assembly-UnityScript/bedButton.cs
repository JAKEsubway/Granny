using System;
using UnityEngine;

[Serializable]
public class bedButton : MonoBehaviour
{
	public GameObject player;

	public GameObject granny;

	public GameObject underBed;

	public GameObject underBedCam;

	public bool PlayerHiding;

	public GameObject joystick;

	public GameObject crouchButton;

	public GameObject soundHolder;

	public GameObject dropButtonHolder;

	public GameObject pickupButton;

	public GameObject openDoorButton;

	public GameObject mittenRing;

	public Texture hideTexture;

	public Texture UnhideTexture;

	public GUITexture button;

	public virtual void Start()
	{
		button.texture = hideTexture;
		PlayerHiding = false;
	}

	public virtual void Update()
	{
		int i = 0;
		Touch[] touches = Input.touches;
		for (int length = touches.Length; i < length; i++)
		{
			if (touches[i].phase == TouchPhase.Ended && GetComponent<GUITexture>().HitTest(touches[i].position))
			{
				if (!PlayerHiding)
				{
					player.SetActive(value: false);
					PlayerHiding = true;
					underBed.SetActive(value: true);
					underBedCam.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
					PlayerHiding = true;
					((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerHidingUnderBed = true;
					((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).hidingUnderBed1 = true;
					joystick.SetActive(value: false);
					crouchButton.SetActive(value: false);
					dropButtonHolder.SetActive(value: false);
					pickupButton.SetActive(value: false);
					openDoorButton.SetActive(value: false);
					mittenRing.SetActive(value: false);
					((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).underBed();
				}
				else
				{
					underBed.SetActive(value: false);
					player.SetActive(value: true);
					player.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
					PlayerHiding = false;
					((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).playerHidingUnderBed = false;
					((EnemyAIGranny)granny.GetComponent(typeof(EnemyAIGranny))).hidingUnderBed1 = false;
					joystick.SetActive(value: true);
					crouchButton.SetActive(value: true);
					dropButtonHolder.SetActive(value: true);
					((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).fromBed();
				}
			}
		}
		if (PlayerHiding)
		{
			button.texture = UnhideTexture;
		}
		else
		{
			button.texture = hideTexture;
		}
	}

	public virtual void Main()
	{
	}
}
