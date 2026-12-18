using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using Boo.Lang.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityScript.Lang;

[Serializable]
public class ControlMenu : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024WaitUntilObjectDestroyed_0024288 : GenericGenerator<WaitForFixedUpdate>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForFixedUpdate>, IEnumerator
		{
			internal object _0024o_0024289;

			public _0024(object o)
			{
				_0024o_0024289 = o;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (RuntimeServices.ToBool(_0024o_0024289))
					{
						result = (Yield(2, new WaitForFixedUpdate()) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal object _0024o_0024290;

		public _0024WaitUntilObjectDestroyed_0024288(object o)
		{
			_0024o_0024290 = o;
		}

		public override IEnumerator<WaitForFixedUpdate> GetEnumerator()
		{
			return new _0024(_0024o_0024290);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024ChangeControls_0024291 : GenericGenerator<Coroutine>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<Coroutine>, IEnumerator
		{
			internal Transform _0024t_0024292;

			internal int _0024_002450_0024293;

			internal Transform[] _0024_002451_0024294;

			internal int _0024_002452_0024295;

			internal ControlMenu _0024self__0024296;

			public _0024(ControlMenu self_)
			{
				_0024self__0024296 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024_002450_0024293 = 0;
					_0024_002451_0024294 = _0024self__0024296.destroyOnLoad;
					for (_0024_002452_0024295 = _0024_002451_0024294.Length; _0024_002450_0024293 < _0024_002452_0024295; _0024_002450_0024293++)
					{
						UnityEngine.Object.Destroy(_0024_002451_0024294[_0024_002450_0024293].gameObject);
					}
					_0024self__0024296.launchIntro.SetActive(value: true);
					result = (Yield(2, _0024self__0024296.StartCoroutine(_0024self__0024296.WaitUntilObjectDestroyed(_0024self__0024296.launchIntro))) ? 1 : 0);
					break;
				case 2:
					_0024self__0024296.displayBackground = true;
					_0024self__0024296.orbEmitter.GetComponent<Renderer>().enabled = true;
					SceneManager.LoadScene(_0024self__0024296.controllers[_0024self__0024296.selection].controlScene);
					UnityEngine.Object.Destroy(_0024self__0024296.gameObject, 1f);
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal ControlMenu _0024self__0024297;

		public _0024ChangeControls_0024291(ControlMenu self_)
		{
			_0024self__0024297 = self_;
		}

		public override IEnumerator<Coroutine> GetEnumerator()
		{
			return new _0024(_0024self__0024297);
		}
	}

	public Texture2D background;

	public bool display;

	public Font font;

	public ControllerScene[] controllers;

	public Transform[] destroyOnLoad;

	public GameObject launchIntro;

	public GameObject orbEmitter;

	private int selection;

	private bool displayBackground;

	public ControlMenu()
	{
		selection = -1;
	}

	public virtual void Start()
	{
		launchIntro.SetActive(value: false);
		orbEmitter.GetComponent<Renderer>().enabled = false;
	}

	public virtual void Update()
	{
		if (display || selection != -1 || Input.touchCount <= 0)
		{
			return;
		}
		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			if (touch.phase == TouchPhase.Began && GetComponent<GUITexture>().HitTest(touch.position))
			{
				display = true;
				displayBackground = false;
				GetComponent<GUITexture>().enabled = false;
			}
		}
	}

	public virtual void OnGUI()
	{
		GUI.skin.font = font;
		if (displayBackground)
		{
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), background, ScaleMode.StretchToFill, alphaBlend: false);
		}
		if (!display)
		{
			return;
		}
		int num = -1;
		int num2 = 60;
		int num3 = 400;
		GUILayout.BeginArea(new Rect((Screen.width - num3) / 2, (Screen.height - num2) / 2, num3, num2));
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		for (int i = 0; i < Extensions.get_length((System.Array)controllers); i++)
		{
			if (GUILayout.Button(controllers[i].label, GUILayout.MinHeight(num2)))
			{
				num = i;
			}
		}
		if (num >= 0)
		{
			selection = num;
			GetComponent<GUITexture>().enabled = false;
			display = false;
			displayBackground = false;
			StartCoroutine(ChangeControls());
		}
		GUILayout.EndHorizontal();
		GUILayout.EndArea();
	}

	public virtual IEnumerator WaitUntilObjectDestroyed(object o)
	{
		return new _0024WaitUntilObjectDestroyed_0024288(o).GetEnumerator();
	}

	public virtual IEnumerator ChangeControls()
	{
		return new _0024ChangeControls_0024291(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
