using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class fadeText : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Start_0024646 : GenericGenerator<YieldInstruction>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<YieldInstruction>, IEnumerator
		{
			internal fadeText _0024self__0024647;

			public _0024(fadeText self_)
			{
				_0024self__0024647 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, _0024self__0024647.StartCoroutine(_0024self__0024647.Fade(0f, 1f, 2f))) ? 1 : 0);
					break;
				case 2:
					_0024self__0024647.buttonReady = true;
					_0024self__0024647.GetComponent<GUITexture>().texture = _0024self__0024647.buttonEffect;
					_0024self__0024647.helpButton.SetActive(value: true);
					_0024self__0024647.quitButton.SetActive(value: true);
					_0024self__0024647.moreGamesButton.SetActive(value: true);
					result = (Yield(3, new WaitForSeconds(0.05f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024647.GetComponent<GUITexture>().texture = _0024self__0024647.playButton;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal fadeText _0024self__0024648;

		public _0024Start_0024646(fadeText self_)
		{
			_0024self__0024648 = self_;
		}

		public override IEnumerator<YieldInstruction> GetEnumerator()
		{
			return new _0024(_0024self__0024648);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024StartFade_0024649 : GenericGenerator<YieldInstruction>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<YieldInstruction>, IEnumerator
		{
			internal fadeText _0024self__0024650;

			public _0024(fadeText self_)
			{
				_0024self__0024650 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024self__0024650.GetComponent<GUITexture>().texture = _0024self__0024650.playButton;
					result = (Yield(2, _0024self__0024650.StartCoroutine(_0024self__0024650.Fade(0f, 1f, 2f))) ? 1 : 0);
					break;
				case 2:
					_0024self__0024650.buttonReady = true;
					_0024self__0024650.GetComponent<GUITexture>().texture = _0024self__0024650.buttonEffect;
					_0024self__0024650.helpButton.SetActive(value: true);
					_0024self__0024650.quitButton.SetActive(value: true);
					_0024self__0024650.moreGamesButton.SetActive(value: true);
					result = (Yield(3, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024650.GetComponent<GUITexture>().texture = _0024self__0024650.playButton;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal fadeText _0024self__0024651;

		public _0024StartFade_0024649(fadeText self_)
		{
			_0024self__0024651 = self_;
		}

		public override IEnumerator<YieldInstruction> GetEnumerator()
		{
			return new _0024(_0024self__0024651);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Fade_0024652 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024653;

			internal float _0024_0024252_0024654;

			internal Color _0024_0024253_0024655;

			internal float _0024startLevel_0024656;

			internal float _0024endLevel_0024657;

			internal fadeText _0024self__0024658;

			public _0024(float startLevel, float endLevel, fadeText self_)
			{
				_0024startLevel_0024656 = startLevel;
				_0024endLevel_0024657 = endLevel;
				_0024self__0024658 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024653 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024653 += Time.deltaTime * _0024self__0024658.fadeTextSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024653 < 0.5f)
					{
						float num = (_0024_0024252_0024654 = Mathf.Lerp(_0024startLevel_0024656, _0024endLevel_0024657, _0024t_0024653));
						Color color = (_0024_0024253_0024655 = _0024self__0024658.text.color);
						float num2 = (_0024_0024253_0024655.a = _0024_0024252_0024654);
						Color color2 = (_0024self__0024658.text.color = _0024_0024253_0024655);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024659;

		internal float _0024endLevel_0024660;

		internal fadeText _0024self__0024661;

		public _0024Fade_0024652(float startLevel, float endLevel, fadeText self_)
		{
			_0024startLevel_0024659 = startLevel;
			_0024endLevel_0024660 = endLevel;
			_0024self__0024661 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024659, _0024endLevel_0024660, _0024self__0024661);
		}
	}

	public GUITexture text;

	public float fadeTextSpeed;

	public bool buttonReady;

	public GameObject ljudHolder;

	public GameObject difficultyMenu;

	public GameObject Menu;

	public GameObject helpButton;

	public GameObject quitButton;

	public GameObject moreGamesButton;

	public Texture buttonEffect;

	public Texture playButton;

	public bool scriptReady;

	public virtual IEnumerator Start()
	{
		return new _0024Start_0024646(this).GetEnumerator();
	}

	public virtual void Update()
	{
		int i = 0;
		Touch[] touches = Input.touches;
		for (int length = touches.Length; i < length; i++)
		{
			if (buttonReady && touches[i].phase == TouchPhase.Ended && GetComponent<GUITexture>().HitTest(touches[i].position))
			{
				buttonReady = false;
				((soundEffectsMenu)ljudHolder.GetComponent(typeof(soundEffectsMenu))).buttonClick();
				float a = 0f;
				Color color = text.color;
				float num = (color.a = a);
				Color color2 = (text.color = color);
				helpButton.SetActive(value: false);
				quitButton.SetActive(value: false);
				moreGamesButton.SetActive(value: false);
				difficultyMenu.SetActive(value: true);
				Menu.SetActive(value: false);
			}
		}
		if (scriptReady)
		{
			scriptReady = false;
			StartCoroutine(StartFade());
		}
	}

	public virtual IEnumerator StartFade()
	{
		return new _0024StartFade_0024649(this).GetEnumerator();
	}

	public virtual IEnumerator Fade(float startLevel, float endLevel, float duration)
	{
		return new _0024Fade_0024652(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
