using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class MomHead : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024faceScare_0024331 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MomHead _0024self__0024332;

			public _0024(MomHead self_)
			{
				_0024self__0024332 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.1f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024332.momFaceScare.SetActive(value: false);
					_0024self__0024332.faceNot = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal MomHead _0024self__0024333;

		public _0024faceScare_0024331(MomHead self_)
		{
			_0024self__0024333 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024333);
		}
	}

	public GameObject momFaceScare;

	public bool faceReady;

	public bool faceNot;

	public GameObject ljudHolder;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (faceReady && !faceNot)
		{
			faceReady = false;
			momFaceScare.SetActive(value: true);
			StartCoroutine(faceScare());
		}
	}

	public virtual IEnumerator faceScare()
	{
		return new _0024faceScare_0024331(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
