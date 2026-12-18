using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class selfDestructMomFly : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Start_0024322 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal selfDestructMomFly _0024self__0024323;

			public _0024(selfDestructMomFly self_)
			{
				_0024self__0024323 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 2:
					UnityEngine.Object.Destroy(_0024self__0024323.head);
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal selfDestructMomFly _0024self__0024324;

		public _0024Start_0024322(selfDestructMomFly self_)
		{
			_0024self__0024324 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024324);
		}
	}

	public GameObject head;

	public virtual IEnumerator Start()
	{
		return new _0024Start_0024322(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
