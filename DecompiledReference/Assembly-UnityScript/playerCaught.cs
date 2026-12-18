using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class playerCaught : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024faceGranny_0024494 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024targetDir_0024495;

			internal float _0024step_0024496;

			internal Vector3 _0024newDir_0024497;

			internal playerCaught _0024self__0024498;

			public _0024(playerCaught self_)
			{
				_0024self__0024498 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024targetDir_0024495 = _0024self__0024498.grannyEye.position - _0024self__0024498.playerEye.position;
					_0024step_0024496 = _0024self__0024498.speed * Time.deltaTime;
					_0024newDir_0024497 = Vector3.RotateTowards(_0024self__0024498.playerEye.forward, _0024targetDir_0024495, _0024step_0024496, 0f);
					Debug.DrawRay(_0024self__0024498.transform.position, _0024newDir_0024497, Color.red);
					_0024self__0024498.playerEye.rotation = Quaternion.LookRotation(_0024newDir_0024497);
					((Footsteps)_0024self__0024498.footstepScriptHolder.GetComponent(typeof(Footsteps))).stopwalk();
					((FPSControllerNEW)_0024self__0024498.player.GetComponent(typeof(FPSControllerNEW))).forwardSpeed = 0f;
					((FPSControllerNEW)_0024self__0024498.player.GetComponent(typeof(FPSControllerNEW))).backwardSpeed = 0f;
					((FPSControllerNEW)_0024self__0024498.player.GetComponent(typeof(FPSControllerNEW))).sidestepSpeed = 0f;
					_0024self__0024498.joystick.SetActive(value: false);
					_0024self__0024498.swipe.SetActive(value: false);
					_0024self__0024498.duckaKnapp.SetActive(value: false);
					_0024self__0024498.optionButton.SetActive(value: false);
					_0024self__0024498.playerStopscript.enabled = false;
					_0024self__0024498.trapButton.SetActive(value: false);
					_0024self__0024498.removeBar.fillAmount = 0f;
					_0024self__0024498.trapBar.SetActive(value: false);
					_0024self__0024498.bedButton1.SetActive(value: false);
					_0024self__0024498.bedButton2.SetActive(value: false);
					_0024self__0024498.bedButton3.SetActive(value: false);
					((openDoors)_0024self__0024498.dooropener.GetComponent(typeof(openDoors))).playerTaken = true;
					((pickUp)_0024self__0024498.seeHolder.GetComponent(typeof(pickUp))).playerTaken = true;
					((pickUp)_0024self__0024498.seeHolder.GetComponent(typeof(pickUp))).dropObject = true;
					if (!_0024self__0024498.soundPlaying)
					{
						_0024self__0024498.soundPlaying = true;
						((soundEffects)_0024self__0024498.soundHolder.GetComponent(typeof(soundEffects))).playerCaught();
					}
					if (((EnemyAIGranny)_0024self__0024498.granny.GetComponent(typeof(EnemyAIGranny))).playerCaughtLastTime)
					{
						result = (Yield(2, new WaitForSeconds(0.8f)) ? 1 : 0);
						break;
					}
					goto IL_0355;
				case 2:
					_0024self__0024498.playerStop.GetComponent<Camera>().fieldOfView = 60f;
					_0024self__0024498.MainCam.GetComponent<Animation>()["PlayerDie"].speed = 1f;
					_0024self__0024498.MainCam.GetComponent<Animation>().CrossFade("PlayerDie");
					goto IL_0355;
				case 3:
					_0024self__0024498.grannyTakePlayer = false;
					_0024self__0024498.StartCoroutine(((endDay)_0024self__0024498.gameController.GetComponent(typeof(endDay))).EndDay());
					YieldDefault(1);
					goto case 1;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0355:
					result = (Yield(3, new WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				}
				return (byte)result != 0;
			}
		}

		internal playerCaught _0024self__0024499;

		public _0024faceGranny_0024494(playerCaught self_)
		{
			_0024self__0024499 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024499);
		}
	}

	public bool grannyTakePlayer;

	public Transform granny;

	public Transform grannyEye;

	public Transform playerEye;

	public float speed;

	public GameObject joystick;

	public GameObject swipe;

	public GameObject duckaKnapp;

	public GameObject optionButton;

	public GameObject footstepScriptHolder;

	public GameObject player;

	public GameObject dooropener;

	public GameObject seeHolder;

	public Image removeBar;

	public GameObject trapButton;

	public GameObject trapBar;

	public GameObject playerStop;

	public GameObject MainCam;

	public MonoBehaviour playerStopscript;

	public bool stopFOV;

	public bool startFOV;

	public float timer;

	public GameObject soundHolder;

	public bool soundPlaying;

	public GameObject gameController;

	public GameObject bedButton1;

	public GameObject bedButton2;

	public GameObject bedButton3;

	public virtual void Start()
	{
		playerStop = GameObject.Find("Main Camera");
		playerStopscript = (MonoBehaviour)playerStop.GetComponent("CameraFollowExample");
	}

	public virtual void Update()
	{
		if (grannyTakePlayer)
		{
			StartCoroutine(faceGranny());
		}
		if (startFOV)
		{
			if (!(playerStop.GetComponent<Camera>().fieldOfView > 30f))
			{
				stopFOV = true;
				startFOV = false;
			}
			if (!stopFOV)
			{
				playerStop.GetComponent<Camera>().fieldOfView = playerStop.GetComponent<Camera>().fieldOfView - 100f * Time.deltaTime;
			}
		}
	}

	public virtual IEnumerator faceGranny()
	{
		return new _0024faceGranny_0024494(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
