using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class startMomHead : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Start_0024325 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal startMomHead _0024self__0024326;

			public _0024(startMomHead self_)
			{
				_0024self__0024326 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(5f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024326.head.SetActive(value: true);
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal startMomHead _0024self__0024327;

		public _0024Start_0024325(startMomHead self_)
		{
			_0024self__0024327 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024327);
		}
	}

	public GameObject head;

	public virtual IEnumerator Start()
	{
		return new _0024Start_0024325(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
