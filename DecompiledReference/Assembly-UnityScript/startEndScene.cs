using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class startEndScene : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Start_0024699 : GenericGenerator<YieldInstruction>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<YieldInstruction>, IEnumerator
		{
			internal float _0024_0024256_0024700;

			internal Color _0024_0024257_0024701;

			internal float _0024_0024258_0024702;

			internal Color _0024_0024259_0024703;

			internal startEndScene _0024self__0024704;

			public _0024(startEndScene self_)
			{
				_0024self__0024704 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, _0024self__0024704.StartCoroutine(_0024self__0024704.Fade(0.5f, 0f, 2f))) ? 1 : 0);
					break;
				case 2:
				{
					float num3 = (_0024_0024256_0024700 = 0f);
					Color color4 = (_0024_0024257_0024701 = _0024self__0024704.blackScreen.color);
					float num4 = (_0024_0024257_0024701.a = _0024_0024256_0024700);
					Color color5 = (_0024self__0024704.blackScreen.color = _0024_0024257_0024701);
					result = (Yield(3, new WaitForSeconds(5f)) ? 1 : 0);
					break;
				}
				case 3:
					_0024self__0024704.fog = true;
					result = (Yield(4, new WaitForSeconds(3f)) ? 1 : 0);
					break;
				case 4:
					_0024self__0024704.fadeBlackSpeed = 0.6f;
					result = (Yield(5, _0024self__0024704.StartCoroutine(_0024self__0024704.Fade(0f, 0.5f, 2f))) ? 1 : 0);
					break;
				case 5:
				{
					float num = (_0024_0024258_0024702 = 0.5f);
					Color color = (_0024_0024259_0024703 = _0024self__0024704.blackScreen.color);
					float num2 = (_0024_0024259_0024703.a = _0024_0024258_0024702);
					Color color2 = (_0024self__0024704.blackScreen.color = _0024_0024259_0024703);
					result = (Yield(6, new WaitForSeconds(3f)) ? 1 : 0);
					break;
				}
				case 6:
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

		internal startEndScene _0024self__0024705;

		public _0024Start_0024699(startEndScene self_)
		{
			_0024self__0024705 = self_;
		}

		public override IEnumerator<YieldInstruction> GetEnumerator()
		{
			return new _0024(_0024self__0024705);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Fade_0024706 : GenericGenerator<object>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<object>, IEnumerator
		{
			internal float _0024t_0024707;

			internal float _0024_0024260_0024708;

			internal Color _0024_0024261_0024709;

			internal float _0024startLevel_0024710;

			internal float _0024endLevel_0024711;

			internal startEndScene _0024self__0024712;

			public _0024(float startLevel, float endLevel, startEndScene self_)
			{
				_0024startLevel_0024710 = startLevel;
				_0024endLevel_0024711 = endLevel;
				_0024self__0024712 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					_0024t_0024707 = 0f;
					goto IL_00b8;
				case 2:
					_0024t_0024707 += Time.deltaTime * _0024self__0024712.fadeBlackSpeed;
					goto IL_00b8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b8:
					if (_0024t_0024707 < 1f)
					{
						float num = (_0024_0024260_0024708 = Mathf.Lerp(_0024startLevel_0024710, _0024endLevel_0024711, _0024t_0024707));
						Color color = (_0024_0024261_0024709 = _0024self__0024712.blackScreen.color);
						float num2 = (_0024_0024261_0024709.a = _0024_0024260_0024708);
						Color color2 = (_0024self__0024712.blackScreen.color = _0024_0024261_0024709);
						result = (YieldDefault(2) ? 1 : 0);
						break;
					}
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal float _0024startLevel_0024713;

		internal float _0024endLevel_0024714;

		internal startEndScene _0024self__0024715;

		public _0024Fade_0024706(float startLevel, float endLevel, startEndScene self_)
		{
			_0024startLevel_0024713 = startLevel;
			_0024endLevel_0024714 = endLevel;
			_0024self__0024715 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024startLevel_0024713, _0024endLevel_0024714, _0024self__0024715);
		}
	}

	public float fadeBlackSpeed;

	public GUITexture blackScreen;

	public float fogEndDistance;

	public bool fog;

	public virtual IEnumerator Start()
	{
		return new _0024Start_0024699(this).GetEnumerator();
	}

	public virtual void Update()
	{
		if (fog)
		{
			RenderSettings.fogEndDistance -= Time.deltaTime * 9f;
			if (!(RenderSettings.fogEndDistance > 0f))
			{
				fog = false;
				RenderSettings.fogEndDistance = 0f;
			}
		}
	}

	public virtual IEnumerator Fade(float startLevel, float endLevel, float duration)
	{
		return new _0024Fade_0024706(startLevel, endLevel, this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
