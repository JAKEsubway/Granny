using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class playerDead : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024startEndScene_0024522 : GenericGenerator<YieldInstruction>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<YieldInstruction>, IEnumerator
		{
			internal float _0024_0024182_0024523;

			internal Color _0024_0024183_0024524;

			internal int _0024_0024184_0024525;

			internal Color _0024_0024185_0024526;

			internal playerDead _0024self__0024527;

			public _0024(playerDead self_)
			{
				_0024self__0024527 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__0024527.playerInBed.SetActive(value: false);
					_0024self__0024527.bloodscreenEnd.SetActive(value: true);
					_0024self__0024527.soundHolder.SetActive(value: true);
					((endSound)_0024self__0024527.soundHolder.GetComponent(typeof(endSound))).startEndSound();
					_0024self__0024527.cam1.SetActive(value: true);
					_0024self__0024527.cellarDoor.SetActive(value: false);
					_0024self__0024527.granny.SetActive(value: false);
					_0024self__0024527.granny.transform.position = _0024self__0024527.GrannyEndPos.position;
					_0024self__0024527.granny.transform.rotation = _0024self__0024527.GrannyEndPos.rotation;
					_0024self__0024527.granny.SetActive(value: true);
					_0024self__0024527.musicHolder.SetActive(value: false);
					_0024self__0024527.blackScreenTexture.SetActive(value: true);
					result = (Yield(2, _0024self__0024527.StartCoroutine(_0024self__0024527.Fade(0.5f, 0f, 2f))) ? 1 : 0);
					break;
				case 2:
					_0024self__0024527.fadeBlackSpeed = 8f;
					result = (Yield(3, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 3:
					((playerInBeartrap)_0024self__0024527.gameController.GetComponent(typeof(playerInBeartrap))).playerHit();
					result = (Yield(4, _0024self__0024527.StartCoroutine(_0024self__0024527.Fade(0f, 0.5f, 2f))) ? 1 : 0);
					break;
				case 4:
					result = (Yield(5, _0024self__0024527.StartCoroutine(_0024self__0024527.Fade(0.5f, 0f, 2f))) ? 1 : 0);
					break;
				case 5:
					_0024self__0024527.player.SetActive(value: false);
					result = (Yield(6, new WaitForSeconds(3.3f)) ? 1 : 0);
					break;
				case 6:
					_0024self__0024527.fadeBlackSpeed = 2f;
					result = (Yield(7, _0024self__0024527.StartCoroutine(_0024self__0024527.Fade(0f, 0.5f, 2f))) ? 1 : 0);
					break;
				case 7:
					result = (Yield(8, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 8:
					_0024self__0024527.fadeBlackSpeed = 0.5f;
					_0024self__0024527.cam1.SetActive(value: false);
					_0024self__0024527.cam2.SetActive(value: true);
					result = (Yield(9, _0024self__0024527.StartCoroutine(_0024self__0024527.Fade(0.5f, 0f, 2f))) ? 1 : 0);
					break;
				case 9:
					result = (Yield(10, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 10:
					_0024self__0024527.fadeBlackSpeed = 8f;
					result = (Yield(11, _0024self__0024527.StartCoroutine(_0024self__0024527.Fade(0f, 0.5f, 2f))) ? 1 : 0);
					break;
				case 11:
					result = (Yield(12, _0024self__0024527.StartCoroutine(_0024self__0024527.Fade(0.5f, 0f, 2f))) ? 1 : 0);
					break;
				case 12:
					result = (Yield(13, new WaitForSeconds(4.1f)) ? 1 : 0);
					break;
				case 13:
					_0024self__0024527.grannyOverPlayer.SetActive(value: true);
					_0024self__0024527.grannyOverPlayerAnim.GetComponent<Animation>()["GrannyEnd"].speed = 3f;
					result = (Yield(14, new WaitForSeconds(0.9f)) ? 1 : 0);
					break;
				case 14:
					result = (Yield(15, _0024self__0024527.StartCoroutine(_0024self__0024527.Fade(0f, 0.5f, 2f))) ? 1 : 0);
					break;
				case 15:
				{
					float num3 = (_0024_0024182_0024523 = 0.5f);
					Color color4 = (_0024_0024183_0024524 = _0024self__0024527.blackScreen.color);
					float num4 = (_0024_0024183_0024524.a = _0024_0024182_0024523);
					Color color5 = (_0024self__0024527.blackScreen.color = _0024_0024183_0024524);
					result = (Yield(16, new WaitForSeconds(3f)) ? 1 : 0);
					break;
				}
				case 16:
					_0024self__0024527.gameOverText.SetActive(value: true);
					result = (Yield(17, new WaitForSeconds(4f)) ? 1 : 0);
					break;
				case 17:
					_0024self__0024527.fadeBlackSpeed = 2f;
					result = (Yield(18, _0024self__0024527.StartCoroutine(_0024self__0024527.FadeGO(0.5f, 0f, 2f))) ? 1 : 0);
					break;
				case 18:
				{
					int num = (_0024_0024184_0024525 = 0);
					Color color = (_0024_0024185_0024526 = _0024self__0024527.gameOverTexture.color);
					float num2 = (_0024_0024185_0024526.a = _0024_0024184_0024525);
					Color color2 = (_0024self__0024527.gameOverTexture.color = _0024_0024185_0024526);
					result = (Yield(19, new WaitForSeconds(3f)) ? 1 : 0);
					break;
				}
				case 19:
					SceneManager.LoadScene("Menu");
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal playerDead _0024self__0024528;

		public _0024startEndScene_0024522(playerDead self_)
		{
			_0024self__0024528 = self_;
		}

		public override IEnumerator<YieldInstruction> GetEnumerator()
		{
			return new _0024(_0024self__0024528);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Fade_0024529 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024530;

			internal float _0024_0024186_0024531;

			internal Color _0024_0024187_0024532;

			internal float _0024startLevel_0024533;

			internal float _0024endLevel_0024534;

			internal playerDead _0024self__0024535;

			public _0024(float startLevel, float endLevel, playerDead self_)
			{
				_0024startLevel_0024533 = startLevel;
				_0024endLevel_0024534 = endLevel;
				_0024self__0024535 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024530 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024530 += Time.deltaTime * _0024self__0024535.fadeBlackSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024530 < 1f)
					{
						float num = (_0024_0024186_0024531 = Mathf.Lerp(_0024startLevel_0024533, _0024endLevel_0024534, _0024t_0024530));
						Color color = (_0024_0024187_0024532 = _0024self__0024535.blackScreen.color);
						float num2 = (_0024_0024187_0024532.a = _0024_0024186_0024531);
						Color color2 = (_0024self__0024535.blackScreen.color = _0024_0024187_0024532);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024536;

		internal float _0024endLevel_0024537;

		internal playerDead _0024self__0024538;

		public _0024Fade_0024529(float startLevel, float endLevel, playerDead self_)
		{
			_0024startLevel_0024536 = startLevel;
			_0024endLevel_0024537 = endLevel;
			_0024self__0024538 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024536, _0024endLevel_0024537, _0024self__0024538);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024FadeGO_0024539 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024540;

			internal float _0024_0024188_0024541;

			internal Color _0024_0024189_0024542;

			internal float _0024startLevel_0024543;

			internal float _0024endLevel_0024544;

			internal playerDead _0024self__0024545;

			public _0024(float startLevel, float endLevel, playerDead self_)
			{
				_0024startLevel_0024543 = startLevel;
				_0024endLevel_0024544 = endLevel;
				_0024self__0024545 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024540 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024540 += Time.deltaTime * _0024self__0024545.fadeBlackSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024540 < 1f)
					{
						float num = (_0024_0024188_0024541 = Mathf.Lerp(_0024startLevel_0024543, _0024endLevel_0024544, _0024t_0024540));
						Color color = (_0024_0024189_0024542 = _0024self__0024545.gameOverTexture.color);
						float num2 = (_0024_0024189_0024542.a = _0024_0024188_0024541);
						Color color2 = (_0024self__0024545.gameOverTexture.color = _0024_0024189_0024542);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024546;

		internal float _0024endLevel_0024547;

		internal playerDead _0024self__0024548;

		public _0024FadeGO_0024539(float startLevel, float endLevel, playerDead self_)
		{
			_0024startLevel_0024546 = startLevel;
			_0024endLevel_0024547 = endLevel;
			_0024self__0024548 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024546, _0024endLevel_0024547, _0024self__0024548);
		}
	}

	public GUITexture blackScreen;

	public GameObject blackScreenTexture;

	public float fadeBlackSpeed;

	public GameObject cam1;

	public GameObject cam2;

	public GameObject player;

	public GameObject granny;

	public GameObject grannyOverPlayer;

	public GameObject grannyOverPlayerAnim;

	public Transform GrannyEndPos;

	public GameObject cellarDoor;

	public GameObject gameController;

	public GameObject bloodscreenEnd;

	public GameObject gameOverText;

	public GUITexture gameOverTexture;

	public GameObject soundHolder;

	public GameObject musicHolder;

	public GameObject playerInBed;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
	}

	public virtual IEnumerator startEndScene()
	{
		return new _0024startEndScene_0024522(this).GetEnumerator();
	}

	public virtual IEnumerator Fade(float startLevel, float endLevel, float duration)
	{
		return new _0024Fade_0024529(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual IEnumerator FadeGO(float startLevel, float endLevel, float duration)
	{
		return new _0024FadeGO_0024539(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
