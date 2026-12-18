using System;
using UnityEngine;

[Serializable]
public class playerCrawl : MonoBehaviour
{
	public GameObject player;

	public GameObject playerHead;

	public GameObject granny;

	public GameObject soundHolder;

	public bool PlayerHukarSig;

	public Texture standTexture;

	public Texture crouchTexture;

	public GUITexture button;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		int i = 0;
		Touch[] touches = Input.touches;
		for (int length = touches.Length; i < length; i++)
		{
			if (touches[i].phase == TouchPhase.Ended && GetComponent<GUITexture>().HitTest(touches[i].position))
			{
				if (!PlayerHukarSig)
				{
					player.GetComponent<CharacterController>().height = 1.8f;
					((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).forwardSpeed = 1f;
					((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).backwardSpeed = 1f;
					((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).sidestepSpeed = 1f;
					((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).playerCrouch = true;
					playerHead.transform.transform.localPosition = new Vector3(0f, -1.58f, 0f);
					((EnemyEye)granny.GetComponent(typeof(EnemyEye))).seeRange = ((EnemyEye)granny.GetComponent(typeof(EnemyEye))).seeRange - 100f;
					PlayerHukarSig = true;
					((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).hukarSig();
				}
				else
				{
					player.GetComponent<CharacterController>().height = 2.76f;
					((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).forwardSpeed = 5f;
					((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).backwardSpeed = 4f;
					((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).sidestepSpeed = 5f;
					((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).playerCrouch = false;
					playerHead.transform.transform.localPosition = new Vector3(0f, -0.786f, 0f);
					((EnemyEye)granny.GetComponent(typeof(EnemyEye))).seeRange = ((EnemyEye)granny.GetComponent(typeof(EnemyEye))).seeRange + 100f;
					PlayerHukarSig = false;
					((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).standUp();
				}
			}
		}
		if (PlayerHukarSig)
		{
			button.texture = crouchTexture;
		}
		else
		{
			button.texture = standTexture;
		}
	}

	public virtual void standUp()
	{
		player.GetComponent<CharacterController>().height = 2.76f;
		((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).forwardSpeed = 5f;
		((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).backwardSpeed = 4f;
		((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).sidestepSpeed = 5f;
		((FPSControllerNEW)player.GetComponent(typeof(FPSControllerNEW))).playerCrouch = false;
		playerHead.transform.transform.localPosition = new Vector3(0f, -0.786f, 0f);
		((EnemyEye)granny.GetComponent(typeof(EnemyEye))).seeRange = 200f;
		PlayerHukarSig = false;
		((soundEffects)soundHolder.GetComponent(typeof(soundEffects))).standUp();
	}

	public virtual void Main()
	{
	}
}
