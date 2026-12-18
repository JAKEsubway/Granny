using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class OpenCloseLeftOldDoor : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDooropen_0024382 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseLeftOldDoor _0024self__0024383;

			public _0024(OpenCloseLeftOldDoor self_)
			{
				_0024self__0024383 = self_;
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
					_0024self__0024383.gameObject.tag = "doorLeftOpen";
					_0024self__0024383.GetComponent<Collider>().enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal OpenCloseLeftOldDoor _0024self__0024384;

		public _0024timerDooropen_0024382(OpenCloseLeftOldDoor self_)
		{
			_0024self__0024384 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024384);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDoorclosed_0024385 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseLeftOldDoor _0024self__0024386;

			public _0024(OpenCloseLeftOldDoor self_)
			{
				_0024self__0024386 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = ((_0024self__0024386.DoorBlocked ? Yield(3, new WaitForSeconds(1f)) : Yield(2, new WaitForSeconds(2f))) ? 1 : 0);
					break;
				case 2:
					_0024self__0024386.gameObject.tag = "doorLeftClosed";
					_0024self__0024386.GetComponent<Collider>().enabled = true;
					goto IL_008d;
				case 3:
					_0024self__0024386.GetComponent<Collider>().enabled = true;
					goto IL_008d;
				case 1:
					{
						result = 0;
						break;
					}
					IL_008d:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal OpenCloseLeftOldDoor _0024self__0024387;

		public _0024timerDoorclosed_0024385(OpenCloseLeftOldDoor self_)
		{
			_0024self__0024387 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024387);
		}
	}

	public bool DoorOpen;

	public GameObject doorStop;

	public bool DoorBlocked;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (!DoorOpen && GetComponent<Animation>().IsPlaying("InnerdoorLeftOpen"))
		{
			DoorOpen = true;
			gameObject.tag = "Untagged";
			((enableDisableCarve)doorStop.GetComponent(typeof(enableDisableCarve))).doorOpenCarve = true;
			GetComponent<Collider>().enabled = false;
			StartCoroutine(timerDooropen());
		}
		if (DoorOpen && GetComponent<Animation>().IsPlaying("InnerdoorLeftClose"))
		{
			DoorOpen = false;
			gameObject.tag = "Untagged";
			((enableDisableCarve)doorStop.GetComponent(typeof(enableDisableCarve))).doorOpenCarve = false;
			GetComponent<Collider>().enabled = false;
			StartCoroutine(timerDoorclosed());
		}
		if (DoorBlocked)
		{
			gameObject.tag = "doorLockedNoKey";
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		return new _0024timerDooropen_0024382(this).GetEnumerator();
	}

	public virtual IEnumerator timerDoorclosed()
	{
		return new _0024timerDoorclosed_0024385(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
