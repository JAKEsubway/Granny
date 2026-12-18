using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class CheckExitDoor : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024openExitdoor_0024412 : GenericGenerator<YieldInstruction>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<YieldInstruction>, IEnumerator
		{
			internal float _0024_0024148_0024413;

			internal Color _0024_0024149_0024414;

			internal float _0024_0024150_0024415;

			internal Color _0024_0024151_0024416;

			internal CheckExitDoor _0024self__0024417;

			public _0024(CheckExitDoor self_)
			{
				_0024self__0024417 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (_0024self__0024417.lampa1ok && _0024self__0024417.lampa2ok && _0024self__0024417.planka1Bort && _0024self__0024417.planka2Bort && _0024self__0024417.hangLockBort && !_0024self__0024417.extraLockPlaced)
					{
						_0024self__0024417.playerStop = GameObject.Find("Main Camera");
						_0024self__0024417.playerStopscript = (MonoBehaviour)_0024self__0024417.playerStop.GetComponent("CameraFollowExample");
						((EnemyAIGranny)_0024self__0024417.Granny.GetComponent(typeof(EnemyAIGranny))).enabled = false;
						((Footsteps)_0024self__0024417.footstepScriptHolder.GetComponent(typeof(Footsteps))).stopwalk();
						((FPSControllerNEW)_0024self__0024417.player.GetComponent(typeof(FPSControllerNEW))).forwardSpeed = 0f;
						((FPSControllerNEW)_0024self__0024417.player.GetComponent(typeof(FPSControllerNEW))).backwardSpeed = 0f;
						((FPSControllerNEW)_0024self__0024417.player.GetComponent(typeof(FPSControllerNEW))).sidestepSpeed = 0f;
						_0024self__0024417.playerStopscript.enabled = false;
						_0024self__0024417.swipe.SetActive(value: false);
						_0024self__0024417.joystick.SetActive(value: false);
						_0024self__0024417.crouchButton.SetActive(value: false);
						_0024self__0024417.trapButton.SetActive(value: false);
						_0024self__0024417.removeBar.fillAmount = 0f;
						_0024self__0024417.trapBar.SetActive(value: false);
						((openDoors)_0024self__0024417.dooropener.GetComponent(typeof(openDoors))).playerTaken = true;
						((pickUp)_0024self__0024417.seeHolder.GetComponent(typeof(pickUp))).playerTaken = true;
						_0024self__0024417.blackScreenTexture.SetActive(value: true);
						((soundEffects)_0024self__0024417.soundHolder.GetComponent(typeof(soundEffects))).openExitDoor();
						result = (Yield(2, _0024self__0024417.StartCoroutine(_0024self__0024417.Fade(0f, 0.5f, 2f))) ? 1 : 0);
						break;
					}
					if (_0024self__0024417.lampa1ok && _0024self__0024417.lampa2ok && _0024self__0024417.planka1Bort && _0024self__0024417.planka2Bort && _0024self__0024417.hangLockBort && _0024self__0024417.extraLockPlaced && _0024self__0024417.DpadlockBort)
					{
						_0024self__0024417.playerStop = GameObject.Find("Main Camera");
						_0024self__0024417.playerStopscript = (MonoBehaviour)_0024self__0024417.playerStop.GetComponent("CameraFollowExample");
						((EnemyAIGranny)_0024self__0024417.Granny.GetComponent(typeof(EnemyAIGranny))).enabled = false;
						((Footsteps)_0024self__0024417.footstepScriptHolder.GetComponent(typeof(Footsteps))).stopwalk();
						((FPSControllerNEW)_0024self__0024417.player.GetComponent(typeof(FPSControllerNEW))).forwardSpeed = 0f;
						((FPSControllerNEW)_0024self__0024417.player.GetComponent(typeof(FPSControllerNEW))).backwardSpeed = 0f;
						((FPSControllerNEW)_0024self__0024417.player.GetComponent(typeof(FPSControllerNEW))).sidestepSpeed = 0f;
						_0024self__0024417.playerStopscript.enabled = false;
						_0024self__0024417.swipe.SetActive(value: false);
						_0024self__0024417.joystick.SetActive(value: false);
						_0024self__0024417.crouchButton.SetActive(value: false);
						_0024self__0024417.trapButton.SetActive(value: false);
						_0024self__0024417.removeBar.fillAmount = 0f;
						_0024self__0024417.trapBar.SetActive(value: false);
						((openDoors)_0024self__0024417.dooropener.GetComponent(typeof(openDoors))).playerTaken = true;
						((pickUp)_0024self__0024417.seeHolder.GetComponent(typeof(pickUp))).playerTaken = true;
						_0024self__0024417.blackScreenTexture.SetActive(value: true);
						((soundEffects)_0024self__0024417.soundHolder.GetComponent(typeof(soundEffects))).openExitDoor();
						result = (Yield(4, _0024self__0024417.StartCoroutine(_0024self__0024417.Fade(0f, 0.5f, 2f))) ? 1 : 0);
						break;
					}
					_0024self__0024417.CantopenDoorYetText.SetActive(value: true);
					((pickUp)_0024self__0024417.seeHolder.GetComponent(typeof(pickUp))).textTimerOnOff = true;
					((pickUp)_0024self__0024417.seeHolder.GetComponent(typeof(pickUp))).textTimer = 0f;
					goto IL_0691;
				case 2:
				{
					float num3 = (_0024_0024148_0024413 = 0.5f);
					Color color4 = (_0024_0024149_0024414 = _0024self__0024417.blackScreen.color);
					float num4 = (_0024_0024149_0024414.a = _0024_0024148_0024413);
					Color color5 = (_0024self__0024417.blackScreen.color = _0024_0024149_0024414);
					result = (Yield(3, new WaitForSeconds(5f)) ? 1 : 0);
					break;
				}
				case 3:
					SceneManager.LoadScene("EndScene");
					goto IL_0691;
				case 4:
				{
					float num = (_0024_0024150_0024415 = 0.5f);
					Color color = (_0024_0024151_0024416 = _0024self__0024417.blackScreen.color);
					float num2 = (_0024_0024151_0024416.a = _0024_0024150_0024415);
					Color color2 = (_0024self__0024417.blackScreen.color = _0024_0024151_0024416);
					result = (Yield(5, new WaitForSeconds(5f)) ? 1 : 0);
					break;
				}
				case 5:
					SceneManager.LoadScene("EndScene");
					goto IL_0691;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0691:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal CheckExitDoor _0024self__0024418;

		public _0024openExitdoor_0024412(CheckExitDoor self_)
		{
			_0024self__0024418 = self_;
		}

		public override IEnumerator<YieldInstruction> GetEnumerator()
		{
			return new _0024(_0024self__0024418);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Fade_0024419 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024420;

			internal float _0024_0024152_0024421;

			internal Color _0024_0024153_0024422;

			internal float _0024startLevel_0024423;

			internal float _0024endLevel_0024424;

			internal CheckExitDoor _0024self__0024425;

			public _0024(float startLevel, float endLevel, CheckExitDoor self_)
			{
				_0024startLevel_0024423 = startLevel;
				_0024endLevel_0024424 = endLevel;
				_0024self__0024425 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024420 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024420 += Time.deltaTime * _0024self__0024425.fadeBlackSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024420 < 1f)
					{
						float num = (_0024_0024152_0024421 = Mathf.Lerp(_0024startLevel_0024423, _0024endLevel_0024424, _0024t_0024420));
						Color color = (_0024_0024153_0024422 = _0024self__0024425.blackScreen.color);
						float num2 = (_0024_0024153_0024422.a = _0024_0024152_0024421);
						Color color2 = (_0024self__0024425.blackScreen.color = _0024_0024153_0024422);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024426;

		internal float _0024endLevel_0024427;

		internal CheckExitDoor _0024self__0024428;

		public _0024Fade_0024419(float startLevel, float endLevel, CheckExitDoor self_)
		{
			_0024startLevel_0024426 = startLevel;
			_0024endLevel_0024427 = endLevel;
			_0024self__0024428 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024426, _0024endLevel_0024427, _0024self__0024428);
		}
	}

	public GUITexture blackScreen;

	public GameObject blackScreenTexture;

	public GameObject Granny;

	public GameObject player;

	public GameObject playerStop;

	public MonoBehaviour playerStopscript;

	public GameObject swipe;

	public GameObject footstepScriptHolder;

	public GameObject joystick;

	public GameObject crouchButton;

	public Image removeBar;

	public GameObject trapButton;

	public GameObject trapBar;

	public GameObject dooropener;

	public GameObject seeHolder;

	public GameObject soundHolder;

	public float fadeBlackSpeed;

	public bool lampa1ok;

	public bool lampa2ok;

	public bool planka1Bort;

	public bool planka2Bort;

	public bool hangLockBort;

	public bool DpadlockBort;

	public GameObject CantopenDoorYetText;

	public GameObject gameController;

	public float counter;

	public float ELtimer;

	public bool startTimer;

	public GameObject extraLock;

	public bool extraLockOK;

	public bool extraLockPlaced;

	public GameObject padlockCodePL1;

	public GameObject padlockCodePL2;

	public GameObject padlockCodePL3;

	public GameObject padlockCodePL4;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (!(counter < 3f) && !(((startNewDay)gameController.GetComponent(typeof(startNewDay))).daysCounter >= 3f) && !extraLockOK)
		{
			extraLockOK = true;
			startTimer = true;
		}
		if (startTimer)
		{
			ELtimer += Time.deltaTime;
			if (!(ELtimer < 15f))
			{
				startTimer = false;
				ExtralockTimer();
			}
		}
	}

	public virtual IEnumerator openExitdoor()
	{
		return new _0024openExitdoor_0024412(this).GetEnumerator();
	}

	public virtual IEnumerator Fade(float startLevel, float endLevel, float duration)
	{
		return new _0024Fade_0024419(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual void ExtralockTimer()
	{
		extraLockPlaced = true;
		extraLock.SetActive(value: true);
		if (PlayerPrefs.GetInt("randomNR") == 1)
		{
			padlockCodePL2.SetActive(value: true);
		}
		else if (PlayerPrefs.GetInt("randomNR") == 2)
		{
			padlockCodePL3.SetActive(value: true);
		}
		else if (PlayerPrefs.GetInt("randomNR") == 3)
		{
			padlockCodePL4.SetActive(value: true);
		}
		else if (PlayerPrefs.GetInt("randomNR") == 4)
		{
			padlockCodePL1.SetActive(value: true);
		}
	}

	public virtual void Main()
	{
	}
}
