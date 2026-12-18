using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class fadecrickers : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Start_0024467 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal fadecrickers _0024self__0024468;

			public _0024(fadecrickers self_)
			{
				_0024self__0024468 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(7f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024468.startFade = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal fadecrickers _0024self__0024469;

		public _0024Start_0024467(fadecrickers self_)
		{
			_0024self__0024469 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024469);
		}
	}

	public float volume;

	public bool startFade;

	public virtual IEnumerator Start()
	{
		return new _0024Start_0024467(this).GetEnumerator();
	}

	public virtual void Update()
	{
		if (startFade)
		{
			GetComponent<AudioSource>().volume = GetComponent<AudioSource>().volume + 0.2f * Time.deltaTime;
		}
	}

	public virtual void Main()
	{
	}
}
