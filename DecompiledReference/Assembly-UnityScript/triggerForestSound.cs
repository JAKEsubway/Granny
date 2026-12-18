using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class triggerForestSound : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024soundTimer_0024716 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal triggerForestSound _0024self__0024717;

			public _0024(triggerForestSound self_)
			{
				_0024self__0024717 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(30f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024717.soundHolder.SetActive(value: false);
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal triggerForestSound _0024self__0024718;

		public _0024soundTimer_0024716(triggerForestSound self_)
		{
			_0024self__0024718 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024718);
		}
	}

	public GameObject soundHolder;

	public virtual void Start()
	{
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			soundHolder.SetActive(value: true);
			StartCoroutine(soundTimer());
		}
	}

	public virtual IEnumerator soundTimer()
	{
		return new _0024soundTimer_0024716(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
