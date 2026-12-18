using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class generatorSound : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024genTimer_0024470 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal generatorSound _0024self__0024471;

			public _0024(generatorSound self_)
			{
				_0024self__0024471 = self_;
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
					_0024self__0024471.runGen();
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal generatorSound _0024self__0024472;

		public _0024genTimer_0024470(generatorSound self_)
		{
			_0024self__0024472 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024472);
		}
	}

	public AudioClip generatorStart;

	public AudioClip generatorRun;

	public virtual void Start()
	{
	}

	public virtual void startGen()
	{
		GetComponent<AudioSource>().PlayOneShot(generatorStart);
		StartCoroutine(genTimer());
	}

	public virtual void runGen()
	{
		GetComponent<AudioSource>().Play();
	}

	public virtual IEnumerator genTimer()
	{
		return new _0024genTimer_0024470(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
