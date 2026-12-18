using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class endDay : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024EndDay_0024445 : GenericGenerator<YieldInstruction>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<YieldInstruction>, IEnumerator
		{
			internal CameraFollowExample _0024script_0024446;

			internal float _0024_0024154_0024447;

			internal Color _0024_0024155_0024448;

			internal float _0024_0024156_0024449;

			internal Color _0024_0024157_0024450;

			internal float _0024_0024158_0024451;

			internal Color _0024_0024159_0024452;

			internal float _0024_0024160_0024453;

			internal Color _0024_0024161_0024454;

			internal endDay _0024self__0024455;

			public _0024(endDay self_)
			{
				_0024self__0024455 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (!_0024self__0024455.enDayStart)
					{
						((backgroundSound)_0024self__0024455.soundHolder2.GetComponent(typeof(backgroundSound))).fadeDown = true;
						_0024self__0024455.enDayStart = true;
						result = (Yield(2, new WaitForSeconds(2f)) ? 1 : 0);
						break;
					}
					goto IL_0751;
				case 2:
					_0024self__0024455.playerStop = GameObject.Find("Main Camera");
					_0024self__0024455.playerStopscript = (MonoBehaviour)_0024self__0024455.playerStop.GetComponent("CameraFollowExample");
					_0024script_0024446 = (CameraFollowExample)_0024self__0024455.playerStop.GetComponent(typeof(CameraFollowExample));
					_0024script_0024446.rotationx = 0f;
					_0024self__0024455.blackScreenTexture.SetActive(value: true);
					result = (Yield(3, _0024self__0024455.StartCoroutine(_0024self__0024455.Fade(0f, 0.5f, 2f))) ? 1 : 0);
					break;
				case 3:
				{
					float num7 = (_0024_0024154_0024447 = 0.5f);
					Color color10 = (_0024_0024155_0024448 = _0024self__0024455.blackScreen.color);
					float num8 = (_0024_0024155_0024448.a = _0024_0024154_0024447);
					Color color11 = (_0024self__0024455.blackScreen.color = _0024_0024155_0024448);
					_0024self__0024455.playerCam.GetComponent<Animation>().Play("PlayerDie");
					_0024self__0024455.playerCam.GetComponent<Animation>()["PlayerDie"].speed = -50f;
					result = (Yield(4, new WaitForSeconds(3f)) ? 1 : 0);
					break;
				}
				case 4:
				{
					_0024self__0024455.playerInBedCam.SetActive(value: true);
					_0024self__0024455.playerStopscript.enabled = true;
					_0024self__0024455.playerCam.GetComponent<Camera>().fieldOfView = 60f;
					_0024self__0024455.swipe.SetActive(value: true);
					_0024self__0024455.playerCam.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
					((FPSControllerNEW)_0024self__0024455.Player.GetComponent(typeof(FPSControllerNEW))).forwardSpeed = 5f;
					((FPSControllerNEW)_0024self__0024455.Player.GetComponent(typeof(FPSControllerNEW))).backwardSpeed = 4f;
					((FPSControllerNEW)_0024self__0024455.Player.GetComponent(typeof(FPSControllerNEW))).sidestepSpeed = 5f;
					_0024self__0024455.playerHead.transform.localEulerAngles = new Vector3(0f, 0f, 0f);
					((openDoors)_0024self__0024455.DoorHolder.GetComponent(typeof(openDoors))).playerTaken = false;
					((pickUp)_0024self__0024455.PickUpHolder.GetComponent(typeof(pickUp))).playerTaken = false;
					((pickUp)_0024self__0024455.PickUpHolder.GetComponent(typeof(pickUp))).dropObject = false;
					((playerCaught)_0024self__0024455.Player.GetComponent(typeof(playerCaught))).soundPlaying = false;
					_0024self__0024455.Player.SetActive(value: false);
					_0024self__0024455.Player.transform.position = _0024self__0024455.PlayerStartPos.position;
					_0024self__0024455.Player.transform.rotation = _0024self__0024455.PlayerStartPos.rotation;
					_0024self__0024455.Granny.SetActive(value: false);
					_0024self__0024455.Granny.transform.position = _0024self__0024455.GrannyStartPos.position;
					_0024self__0024455.Granny.SetActive(value: true);
					float num = (_0024_0024156_0024449 = 0f);
					Color color = (_0024_0024157_0024450 = _0024self__0024455.joystickTexture.color);
					float num2 = (_0024_0024157_0024450.a = _0024_0024156_0024449);
					Color color2 = (_0024self__0024455.joystickTexture.color = _0024_0024157_0024450);
					float num3 = (_0024_0024158_0024451 = 0f);
					Color color4 = (_0024_0024159_0024452 = _0024self__0024455.joystickRingTexture.color);
					float num4 = (_0024_0024159_0024452.a = _0024_0024158_0024451);
					Color color5 = (_0024self__0024455.joystickRingTexture.color = _0024_0024159_0024452);
					_0024self__0024455.joystick.SetActive(value: false);
					_0024self__0024455.crouchButton.SetActive(value: false);
					_0024self__0024455.optionButton.SetActive(value: false);
					_0024self__0024455.bloodScreen.SetActive(value: true);
					float num5 = (_0024_0024160_0024453 = 0.5f);
					Color color7 = (_0024_0024161_0024454 = _0024self__0024455.bloodScreenTexture.color);
					float num6 = (_0024_0024161_0024454.a = _0024_0024160_0024453);
					Color color8 = (_0024self__0024455.bloodScreenTexture.color = _0024_0024161_0024454);
					_0024self__0024455.bloodScreen.SetActive(value: false);
					_0024self__0024455.bedButton1.SetActive(value: false);
					_0024self__0024455.bedButton2.SetActive(value: false);
					_0024self__0024455.bedButton3.SetActive(value: false);
					_0024self__0024455.trapButton.SetActive(value: true);
					_0024self__0024455.trapBar.SetActive(value: true);
					_0024self__0024455.trapButtonGUI.enabled = false;
					((EnemyAIGranny)_0024self__0024455.Granny.GetComponent(typeof(EnemyAIGranny))).playerGetCaught = false;
					((EnemyAIGranny)_0024self__0024455.Granny.GetComponent(typeof(EnemyAIGranny))).attackingPlayer = false;
					((EnemyAIGranny)_0024self__0024455.Granny.GetComponent(typeof(EnemyAIGranny))).huntPlayer = false;
					((EnemyAIGranny)_0024self__0024455.Granny.GetComponent(typeof(EnemyAIGranny))).enabled = false;
					_0024self__0024455.mittPrick.SetActive(value: false);
					_0024self__0024455.playerBedAnim.GetComponent<Animation>().Play("PlayerInBed");
					_0024self__0024455.playerBedAnim.GetComponent<Animation>()["PlayerInBed"].speed = -50f;
					_0024self__0024455.StartCoroutine(((furnitureControlls)_0024self__0024455.furnitureHolder.GetComponent(typeof(furnitureControlls))).cleanUp());
					_0024self__0024455.StartCoroutine(((startNewDay)_0024self__0024455.daysCountHolder.GetComponent(typeof(startNewDay))).newDay());
					((resetDay)_0024self__0024455.daysCountHolder.GetComponent(typeof(resetDay))).resetDays();
					_0024self__0024455.beartrapDestroy();
					_0024self__0024455.enDayStart = false;
					goto IL_0751;
				}
				case 1:
					{
						result = 0;
						break;
					}
					IL_0751:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal endDay _0024self__0024456;

		public _0024EndDay_0024445(endDay self_)
		{
			_0024self__0024456 = self_;
		}

		public override IEnumerator<YieldInstruction> GetEnumerator()
		{
			return new _0024(_0024self__0024456);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Fade_0024457 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024458;

			internal float _0024_0024162_0024459;

			internal Color _0024_0024163_0024460;

			internal float _0024startLevel_0024461;

			internal float _0024endLevel_0024462;

			internal endDay _0024self__0024463;

			public _0024(float startLevel, float endLevel, endDay self_)
			{
				_0024startLevel_0024461 = startLevel;
				_0024endLevel_0024462 = endLevel;
				_0024self__0024463 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024458 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024458 += Time.deltaTime * _0024self__0024463.fadeBlackSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024458 < 1f)
					{
						float num = (_0024_0024162_0024459 = Mathf.Lerp(_0024startLevel_0024461, _0024endLevel_0024462, _0024t_0024458));
						Color color = (_0024_0024163_0024460 = _0024self__0024463.blackScreen.color);
						float num2 = (_0024_0024163_0024460.a = _0024_0024162_0024459);
						Color color2 = (_0024self__0024463.blackScreen.color = _0024_0024163_0024460);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024464;

		internal float _0024endLevel_0024465;

		internal endDay _0024self__0024466;

		public _0024Fade_0024457(float startLevel, float endLevel, endDay self_)
		{
			_0024startLevel_0024464 = startLevel;
			_0024endLevel_0024465 = endLevel;
			_0024self__0024466 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024464, _0024endLevel_0024465, _0024self__0024466);
		}
	}

	public GUITexture blackScreen;

	public GameObject blackScreenTexture;

	public float fadeBlackSpeed;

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

	public MonoBehaviour playerStopscript;

	public GameObject playerStop;

	public GameObject swipe;

	public GameObject furnitureHolder;

	public GameObject DoorHolder;

	public GameObject PickUpHolder;

	public GameObject bloodScreen;

	public GUITexture bloodScreenTexture;

	public GameObject[] beartraps;

	public GameObject bedButton1;

	public GameObject bedButton2;

	public GameObject bedButton3;

	public GUITexture trapButtonGUI;

	public GameObject trapButton;

	public GameObject trapBar;

	public bool enDayStart;

	public GameObject soundHolder2;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
	}

	public virtual IEnumerator EndDay()
	{
		return new _0024EndDay_0024445(this).GetEnumerator();
	}

	public virtual IEnumerator Fade(float startLevel, float endLevel, float duration)
	{
		return new _0024Fade_0024457(startLevel, endLevel, this).GetEnumerator();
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
