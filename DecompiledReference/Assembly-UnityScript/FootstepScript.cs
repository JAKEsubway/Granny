using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class FootstepScript : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024Playerwalk_0024432 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal FootstepScript _0024self__0024433;

			public _0024(FootstepScript self_)
			{
				_0024self__0024433 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (_0024self__0024433.step)
					{
						_0024self__0024433.step = false;
						_0024self__0024433.GetComponent<AudioSource>().clip = _0024self__0024433.footstepConcrete[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024433.footstepConcrete))];
						_0024self__0024433.GetComponent<AudioSource>().volume = 1f;
						_0024self__0024433.GetComponent<AudioSource>().Play();
						result = (Yield(2, new WaitForSeconds(_0024self__0024433.audioStepLengthWalk)) ? 1 : 0);
						break;
					}
					goto IL_00b0;
				case 2:
					_0024self__0024433.step = true;
					goto IL_00b0;
				case 1:
					{
						result = 0;
						break;
					}
					IL_00b0:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal FootstepScript _0024self__0024434;

		public _0024Playerwalk_0024432(FootstepScript self_)
		{
			_0024self__0024434 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024434);
		}
	}

	public AudioClip[] footstepConcrete;

	public bool step;

	public bool startWalking;

	public float audioStepLengthWalk;

	public FootstepScript()
	{
		step = true;
		startWalking = true;
		audioStepLengthWalk = 0.45f;
	}

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (startWalking && !step)
		{
			step = true;
			StartCoroutine(Playerwalk());
		}
	}

	public virtual void walk()
	{
		startWalking = true;
	}

	public virtual IEnumerator Playerwalk()
	{
		return new _0024Playerwalk_0024432(this).GetEnumerator();
	}

	public virtual void stopwalk()
	{
		startWalking = false;
		step = false;
		GetComponent<AudioSource>().Stop();
	}

	public virtual void Main()
	{
	}
}
