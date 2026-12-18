using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class fadeText1 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Start_0024662 : GenericGenerator<YieldInstruction>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<YieldInstruction>, IEnumerator
		{
			internal fadeText1 _0024self__0024663;

			public _0024(fadeText1 self_)
			{
				_0024self__0024663 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(2f)) ? 1 : 0);
					break;
				case 2:
					result = (Yield(3, _0024self__0024663.StartCoroutine(_0024self__0024663.Fade(1f, 0f, 2f))) ? 1 : 0);
					break;
				case 3:
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal fadeText1 _0024self__0024664;

		public _0024Start_0024662(fadeText1 self_)
		{
			_0024self__0024664 = self_;
		}

		public override IEnumerator<YieldInstruction> GetEnumerator()
		{
			return new _0024(_0024self__0024664);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Fade_0024665 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024666;

			internal float _0024_0024254_0024667;

			internal Color _0024_0024255_0024668;

			internal float _0024startLevel_0024669;

			internal float _0024endLevel_0024670;

			internal fadeText1 _0024self__0024671;

			public _0024(float startLevel, float endLevel, fadeText1 self_)
			{
				_0024startLevel_0024669 = startLevel;
				_0024endLevel_0024670 = endLevel;
				_0024self__0024671 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024666 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024666 += Time.deltaTime * _0024self__0024671.fadeTextSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024666 < 1f)
					{
						float num = (_0024_0024254_0024667 = Mathf.Lerp(_0024startLevel_0024669, _0024endLevel_0024670, _0024t_0024666));
						Color color = (_0024_0024255_0024668 = _0024self__0024671.text.color);
						float num2 = (_0024_0024255_0024668.a = _0024_0024254_0024667);
						Color color2 = (_0024self__0024671.text.color = _0024_0024255_0024668);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024672;

		internal float _0024endLevel_0024673;

		internal fadeText1 _0024self__0024674;

		public _0024Fade_0024665(float startLevel, float endLevel, fadeText1 self_)
		{
			_0024startLevel_0024672 = startLevel;
			_0024endLevel_0024673 = endLevel;
			_0024self__0024674 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024672, _0024endLevel_0024673, _0024self__0024674);
		}
	}

	public GUITexture text;

	public float fadeTextSpeed;

	public virtual IEnumerator Start()
	{
		return new _0024Start_0024662(this).GetEnumerator();
	}

	public virtual IEnumerator Fade(float startLevel, float endLevel, float duration)
	{
		return new _0024Fade_0024665(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
