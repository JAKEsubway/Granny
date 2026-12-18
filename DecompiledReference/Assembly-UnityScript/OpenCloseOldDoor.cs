using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class OpenCloseOldDoor : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDooropen_0024400 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseOldDoor _0024self__0024401;

			public _0024(OpenCloseOldDoor self_)
			{
				_0024self__0024401 = self_;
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
					_0024self__0024401.gameObject.tag = "doorOpen";
					_0024self__0024401.GetComponent<Collider>().enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal OpenCloseOldDoor _0024self__0024402;

		public _0024timerDooropen_0024400(OpenCloseOldDoor self_)
		{
			_0024self__0024402 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024402);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDoorclosed_0024403 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseOldDoor _0024self__0024404;

			public _0024(OpenCloseOldDoor self_)
			{
				_0024self__0024404 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = ((_0024self__0024404.DoorBlocked ? Yield(3, new WaitForSeconds(1f)) : Yield(2, new WaitForSeconds(2f))) ? 1 : 0);
					break;
				case 2:
					_0024self__0024404.gameObject.tag = "doorClosed";
					_0024self__0024404.GetComponent<Collider>().enabled = true;
					goto IL_008d;
				case 3:
					_0024self__0024404.GetComponent<Collider>().enabled = true;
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

		internal OpenCloseOldDoor _0024self__0024405;

		public _0024timerDoorclosed_0024403(OpenCloseOldDoor self_)
		{
			_0024self__0024405 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024405);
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
		if (!DoorOpen && GetComponent<Animation>().IsPlaying("InnerdoorOpen"))
		{
			DoorOpen = true;
			gameObject.tag = "Untagged";
			((enableDisableCarve)doorStop.GetComponent(typeof(enableDisableCarve))).doorOpenCarve = true;
			GetComponent<Collider>().enabled = false;
			StartCoroutine(timerDooropen());
		}
		if (DoorOpen && GetComponent<Animation>().IsPlaying("InnerdoorClose"))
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
		return new _0024timerDooropen_0024400(this).GetEnumerator();
	}

	public virtual IEnumerator timerDoorclosed()
	{
		return new _0024timerDoorclosed_0024403(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
