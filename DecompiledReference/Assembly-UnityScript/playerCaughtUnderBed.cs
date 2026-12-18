using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class playerCaughtUnderBed : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024EndDayUnderBed_0024500 : GenericGenerator<YieldInstruction>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<YieldInstruction>, IEnumerator
		{
			internal CameraFollowExample _0024script_0024501;

			internal float _0024_0024172_0024502;

			internal Color _0024_0024173_0024503;

			internal float _0024_0024174_0024504;

			internal Color _0024_0024175_0024505;

			internal float _0024_0024176_0024506;

			internal Color _0024_0024177_0024507;

			internal float _0024_0024178_0024508;

			internal Color _0024_0024179_0024509;

			internal playerCaughtUnderBed _0024self__0024510;

			public _0024(playerCaughtUnderBed self_)
			{
				_0024self__0024510 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(1.7f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024510.blackScreenTexture.SetActive(value: true);
					result = (Yield(3, _0024self__0024510.StartCoroutine(_0024self__0024510.Fade2(0f, 1f, 2f))) ? 1 : 0);
					break;
				case 3:
				{
					float num7 = (_0024_0024172_0024502 = 0.5f);
					Color color10 = (_0024_0024173_0024503 = _0024self__0024510.blackScreen.color);
					float num8 = (_0024_0024173_0024503.a = _0024_0024172_0024502);
					Color color11 = (_0024self__0024510.blackScreen.color = _0024_0024173_0024503);
					((backgroundSound)_0024self__0024510.soundHolder2.GetComponent(typeof(backgroundSound))).fadeDown = true;
					result = (Yield(4, new WaitForSeconds(3f)) ? 1 : 0);
					break;
				}
				case 4:
					_0024self__0024510.allBedButtons.SetActive(value: true);
					if (_0024self__0024510.bedCam1Holder.activeSelf)
					{
						_0024self__0024510.bedCam1.GetComponent<bedEyes>().lookAtGranny = false;
						_0024self__0024510.bedCam1.GetComponent<bedEyes>().playerStopscript.enabled = true;
						_0024self__0024510.bedCam1.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
						_0024self__0024510.bedCam1Holder.SetActive(value: false);
					}
					if (_0024self__0024510.bedCam2Holder.activeSelf)
					{
						_0024self__0024510.bedCam2.GetComponent<bedEyes2>().lookAtGranny = false;
						_0024self__0024510.bedCam2.GetComponent<bedEyes2>().playerStopscript.enabled = true;
						_0024self__0024510.bedCam2.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
						_0024self__0024510.bedCam2Holder.SetActive(value: false);
					}
					if (_0024self__0024510.bedCam3Holder.activeSelf)
					{
						_0024self__0024510.bedCam3.GetComponent<bedEyes3>().lookAtGranny = false;
						_0024self__0024510.bedCam3.GetComponent<bedEyes3>().playerStopscript.enabled = true;
						_0024self__0024510.bedCam3.transform.localEulerAngles = new Vector3(0f, 270f, 0f);
						_0024self__0024510.bedCam3Holder.SetActive(value: false);
					}
					if (_0024self__0024510.bedButton1.activeSelf)
					{
						_0024self__0024510.bedButton1.GetComponent<bedButton>().PlayerHiding = false;
						_0024self__0024510.bedButton1.SetActive(value: false);
					}
					if (_0024self__0024510.bedButton2.activeSelf)
					{
						_0024self__0024510.bedButton2.GetComponent<bedButton2>().PlayerHiding = false;
						_0024self__0024510.bedButton2.SetActive(value: false);
					}
					if (_0024self__0024510.bedButton3.activeSelf)
					{
						_0024self__0024510.bedButton3.GetComponent<bedButton3>().PlayerHiding = false;
						_0024self__0024510.bedButton3.SetActive(value: false);
					}
					_0024self__0024510.Player.SetActive(value: true);
					((openDoors)_0024self__0024510.DoorHolder.GetComponent(typeof(openDoors))).playerTaken = true;
					((pickUp)_0024self__0024510.PickUpHolder.GetComponent(typeof(pickUp))).playerTaken = true;
					_0024self__0024510.playerStop = GameObject.Find("Main Camera");
					_0024self__0024510.playerStopscript = (MonoBehaviour)_0024self__0024510.playerStop.GetComponent("CameraFollowExample");
					_0024script_0024501 = (CameraFollowExample)_0024self__0024510.playerStop.GetComponent(typeof(CameraFollowExample));
					_0024script_0024501.rotationx = 0f;
					_0024self__0024510.playerCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
					((pickUp)_0024self__0024510.PickUpHolder.GetComponent(typeof(pickUp))).dropObject = true;
					result = (Yield(5, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 5:
				{
					((openDoors)_0024self__0024510.DoorHolder.GetComponent(typeof(openDoors))).playerTaken = false;
					((pickUp)_0024self__0024510.PickUpHolder.GetComponent(typeof(pickUp))).playerTaken = false;
					_0024self__0024510.Player.SetActive(value: false);
					_0024self__0024510.dropButtonHolder.SetActive(value: true);
					_0024self__0024510.dropButton.SetActive(value: false);
					_0024self__0024510.playerInBedCam.SetActive(value: true);
					_0024self__0024510.Player.transform.position = _0024self__0024510.PlayerStartPos.position;
					_0024self__0024510.Player.transform.rotation = _0024self__0024510.PlayerStartPos.rotation;
					_0024self__0024510.Granny.SetActive(value: false);
					_0024self__0024510.Granny.transform.position = _0024self__0024510.GrannyStartPos.position;
					_0024self__0024510.Granny.SetActive(value: true);
					float num = (_0024_0024174_0024504 = 0.5f);
					Color color = (_0024_0024175_0024505 = _0024self__0024510.joystickTexture.color);
					float num2 = (_0024_0024175_0024505.a = _0024_0024174_0024504);
					Color color2 = (_0024self__0024510.joystickTexture.color = _0024_0024175_0024505);
					float num3 = (_0024_0024176_0024506 = 0.5f);
					Color color4 = (_0024_0024177_0024507 = _0024self__0024510.joystickRingTexture.color);
					float num4 = (_0024_0024177_0024507.a = _0024_0024176_0024506);
					Color color5 = (_0024self__0024510.joystickRingTexture.color = _0024_0024177_0024507);
					_0024self__0024510.joystick.SetActive(value: false);
					_0024self__0024510.crouchButton.SetActive(value: false);
					_0024self__0024510.optionButton.SetActive(value: false);
					_0024self__0024510.bloodScreen.SetActive(value: true);
					float num5 = (_0024_0024178_0024508 = 0.5f);
					Color color7 = (_0024_0024179_0024509 = _0024self__0024510.bloodScreenTexture.color);
					float num6 = (_0024_0024179_0024509.a = _0024_0024178_0024508);
					Color color8 = (_0024self__0024510.bloodScreenTexture.color = _0024_0024179_0024509);
					_0024self__0024510.bloodScreen.SetActive(value: false);
					_0024self__0024510.allBedButtons.SetActive(value: true);
					if (_0024self__0024510.bedCam1Holder.activeSelf)
					{
						_0024self__0024510.bedCam1.GetComponent<bedEyes>().lookAtGranny = false;
						_0024self__0024510.bedCam1.GetComponent<bedEyes>().playerStopscript.enabled = true;
						_0024self__0024510.bedCam1.transform.localEulerAngles = new Vector3(0f, -90f, 0f);
						_0024self__0024510.bedCam1Holder.SetActive(value: false);
					}
					if (_0024self__0024510.bedCam2Holder.activeSelf)
					{
						_0024self__0024510.bedCam2.GetComponent<bedEyes2>().lookAtGranny = false;
						_0024self__0024510.bedCam2.GetComponent<bedEyes2>().playerStopscript.enabled = true;
						_0024self__0024510.bedCam2.transform.localEulerAngles = new Vector3(0f, 90f, 0f);
						_0024self__0024510.bedCam2Holder.SetActive(value: false);
					}
					if (_0024self__0024510.bedCam3Holder.activeSelf)
					{
						_0024self__0024510.bedCam3.GetComponent<bedEyes3>().lookAtGranny = false;
						_0024self__0024510.bedCam3.GetComponent<bedEyes3>().playerStopscript.enabled = true;
						_0024self__0024510.bedCam3.transform.localEulerAngles = new Vector3(0f, 270f, 0f);
						_0024self__0024510.bedCam3Holder.SetActive(value: false);
					}
					if (_0024self__0024510.bedButton1.activeSelf)
					{
						_0024self__0024510.bedButton1.GetComponent<bedButton>().PlayerHiding = false;
						_0024self__0024510.bedButton1.SetActive(value: false);
					}
					if (_0024self__0024510.bedButton2.activeSelf)
					{
						_0024self__0024510.bedButton2.GetComponent<bedButton2>().PlayerHiding = false;
						_0024self__0024510.bedButton2.SetActive(value: false);
					}
					if (_0024self__0024510.bedButton3.activeSelf)
					{
						_0024self__0024510.bedButton3.GetComponent<bedButton3>().PlayerHiding = false;
						_0024self__0024510.bedButton3.SetActive(value: false);
					}
					((EnemyAIGranny)_0024self__0024510.Granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught = false;
					((EnemyAIGranny)_0024self__0024510.Granny.GetComponent(typeof(EnemyAIGranny))).attackingPlayer = false;
					((EnemyAIGranny)_0024self__0024510.Granny.GetComponent(typeof(EnemyAIGranny))).huntPlayer = false;
					((EnemyAIGranny)_0024self__0024510.Granny.GetComponent(typeof(EnemyAIGranny))).enabled = false;
					((EnemyAIGranny)_0024self__0024510.Granny.GetComponent(typeof(EnemyAIGranny))).grannyLookUnderBed = false;
					((EnemyAIGranny)_0024self__0024510.Granny.GetComponent(typeof(EnemyAIGranny))).hidingUnderBed1 = false;
					((EnemyAIGranny)_0024self__0024510.Granny.GetComponent(typeof(EnemyAIGranny))).hidingUnderBed2 = false;
					((EnemyAIGranny)_0024self__0024510.Granny.GetComponent(typeof(EnemyAIGranny))).hidingUnderBed3 = false;
					((EnemyAIGranny)_0024self__0024510.Granny.GetComponent(typeof(EnemyAIGranny))).playerHidingUnderBed = false;
					_0024self__0024510.mittPrick.SetActive(value: false);
					_0024self__0024510.playerBedAnim.GetComponent<Animation>().Play("PlayerInBed");
					_0024self__0024510.playerBedAnim.GetComponent<Animation>()["PlayerInBed"].speed = -50f;
					_0024self__0024510.StartCoroutine(((furnitureControlls)_0024self__0024510.furnitureHolder.GetComponent(typeof(furnitureControlls))).cleanUp());
					_0024self__0024510.StartCoroutine(((startNewDay)_0024self__0024510.daysCountHolder.GetComponent(typeof(startNewDay))).newDay());
					((resetDay)_0024self__0024510.daysCountHolder.GetComponent(typeof(resetDay))).resetDays();
					_0024self__0024510.beartrapDestroy();
					YieldDefault(1);
					goto case 1;
				}
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal playerCaughtUnderBed _0024self__0024511;

		public _0024EndDayUnderBed_0024500(playerCaughtUnderBed self_)
		{
			_0024self__0024511 = self_;
		}

		public override IEnumerator<YieldInstruction> GetEnumerator()
		{
			return new _0024(_0024self__0024511);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Fade2_0024512 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024513;

			internal float _0024_0024180_0024514;

			internal Color _0024_0024181_0024515;

			internal float _0024startLevel_0024516;

			internal float _0024endLevel_0024517;

			internal playerCaughtUnderBed _0024self__0024518;

			public _0024(float startLevel, float endLevel, playerCaughtUnderBed self_)
			{
				_0024startLevel_0024516 = startLevel;
				_0024endLevel_0024517 = endLevel;
				_0024self__0024518 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024513 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024513 += Time.deltaTime * _0024self__0024518.fadeBlackSpeed2;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024513 < 1f)
					{
						float num = (_0024_0024180_0024514 = Mathf.Lerp(_0024startLevel_0024516, _0024endLevel_0024517, _0024t_0024513));
						Color color = (_0024_0024181_0024515 = _0024self__0024518.blackScreen.color);
						float num2 = (_0024_0024181_0024515.a = _0024_0024180_0024514);
						Color color2 = (_0024self__0024518.blackScreen.color = _0024_0024181_0024515);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024519;

		internal float _0024endLevel_0024520;

		internal playerCaughtUnderBed _0024self__0024521;

		public _0024Fade2_0024512(float startLevel, float endLevel, playerCaughtUnderBed self_)
		{
			_0024startLevel_0024519 = startLevel;
			_0024endLevel_0024520 = endLevel;
			_0024self__0024521 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024519, _0024endLevel_0024520, _0024self__0024521);
		}
	}

	public GUITexture blackScreen;

	public GameObject blackScreenTexture;

	public float fadeBlackSpeed2;

	public GameObject daysCountHolder;

	public GameObject playerBedAnim;

	public GameObject playerInBedCam;

	public GameObject Granny;

	public GameObject Player;

	public Transform PlayerStartPos;

	public Transform GrannyStartPos;

	public Transform playerCam;

	public Transform playerHead;

	public GameObject joystick;

	public GUITexture joystickTexture;

	public GUITexture joystickRingTexture;

	public GameObject crouchButton;

	public GameObject optionButton;

	public GameObject mittPrick;

	public GameObject furnitureHolder;

	public GameObject bloodScreen;

	public GUITexture bloodScreenTexture;

	public GameObject[] beartraps;

	public GameObject allBedButtons;

	public GameObject bedCam1Holder;

	public GameObject bedCam2Holder;

	public GameObject bedCam3Holder;

	public GameObject bedCam1;

	public GameObject bedCam2;

	public GameObject bedCam3;

	public GameObject bedButton1;

	public GameObject bedButton2;

	public GameObject bedButton3;

	public MonoBehaviour playerStopscript;

	public GameObject playerStop;

	public GameObject DoorHolder;

	public GameObject PickUpHolder;

	public GameObject dropButtonHolder;

	public GameObject dropButton;

	public GameObject soundHolder2;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
	}

	public virtual IEnumerator EndDayUnderBed()
	{
		return new _0024EndDayUnderBed_0024500(this).GetEnumerator();
	}

	public virtual IEnumerator Fade2(float startLevel, float endLevel, float duration)
	{
		return new _0024Fade2_0024512(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual void beartrapDestroy()
	{
		beartraps = GameObject.FindGameObjectsWithTag("BearTrapActivated");
		for (int i = 0; i < Extensions.get_length((System.Array)beartraps); i++)
		{
			UnityEngine.Object.Destroy(beartraps[i]);
		}
	}

	public virtual void Main()
	{
	}
}
