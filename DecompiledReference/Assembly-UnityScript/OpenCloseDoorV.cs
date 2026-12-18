using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class OpenCloseDoorV : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDooropen_0024334 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseDoorV _0024self__0024335;

			public _0024(OpenCloseDoorV self_)
			{
				_0024self__0024335 = self_;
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
					_0024self__0024335.gameObject.tag = "innerdoorHOpen";
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal OpenCloseDoorV _0024self__0024336;

		public _0024timerDooropen_0024334(OpenCloseDoorV self_)
		{
			_0024self__0024336 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024336);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDoorclosed_0024337 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseDoorV _0024self__0024338;

			public _0024(OpenCloseDoorV self_)
			{
				_0024self__0024338 = self_;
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
					_0024self__0024338.gameObject.tag = "innerdoorHClosed";
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal OpenCloseDoorV _0024self__0024339;

		public _0024timerDoorclosed_0024337(OpenCloseDoorV self_)
		{
			_0024self__0024339 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024339);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDoorVopen_0024340 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseDoorV _0024self__0024341;

			public _0024(OpenCloseDoorV self_)
			{
				_0024self__0024341 = self_;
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
					_0024self__0024341.gameObject.tag = "innerdoorVOpen";
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal OpenCloseDoorV _0024self__0024342;

		public _0024timerDoorVopen_0024340(OpenCloseDoorV self_)
		{
			_0024self__0024342 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024342);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDoorVclosed_0024343 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseDoorV _0024self__0024344;

			public _0024(OpenCloseDoorV self_)
			{
				_0024self__0024344 = self_;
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
					_0024self__0024344.gameObject.tag = "innerdoorVClosed";
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal OpenCloseDoorV _0024self__0024345;

		public _0024timerDoorVclosed_0024343(OpenCloseDoorV self_)
		{
			_0024self__0024345 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024345);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024removeDoor_0024346 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseDoorV _0024self__0024347;

			public _0024(OpenCloseDoorV self_)
			{
				_0024self__0024347 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(10f)) ? 1 : 0);
					break;
				case 2:
					UnityEngine.Object.Destroy(_0024self__0024347.gameObject);
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal OpenCloseDoorV _0024self__0024348;

		public _0024removeDoor_0024346(OpenCloseDoorV self_)
		{
			_0024self__0024348 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024348);
		}
	}

	public bool doorOpen;

	public float doorHealth;

	public bool doorDead;

	public GameObject doorStop;

	public AudioClip doorDeadLjud;

	public virtual void Start()
	{
		doorHealth = 100f;
	}

	public virtual void Update()
	{
		if (!(doorHealth > 0f) && !doorDead)
		{
			doorDead = true;
			GetComponent<Animation>().Play("InnerDoorVSmash");
			gameObject.tag = "Untagged";
			GetComponent<Collider>().enabled = false;
			doorStop.SetActive(value: false);
			AudioSource.PlayClipAtPoint(doorDeadLjud, transform.position);
			StartCoroutine(removeDoor());
		}
		if (!doorOpen && GetComponent<Animation>().IsPlaying("InnerDoorHOpen"))
		{
			doorOpen = true;
			gameObject.tag = null;
			StartCoroutine(timerDooropen());
		}
		if (doorOpen && GetComponent<Animation>().IsPlaying("InnerDoorHClose"))
		{
			doorOpen = false;
			gameObject.tag = null;
			StartCoroutine(timerDoorclosed());
		}
		if (!doorOpen && GetComponent<Animation>().IsPlaying("InnerDoorVOpen"))
		{
			doorOpen = true;
			gameObject.tag = null;
			StartCoroutine(timerDoorVopen());
		}
		if (doorOpen && GetComponent<Animation>().IsPlaying("InnerDoorVClose"))
		{
			doorOpen = false;
			gameObject.tag = null;
			StartCoroutine(timerDoorVclosed());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		return new _0024timerDooropen_0024334(this).GetEnumerator();
	}

	public virtual IEnumerator timerDoorclosed()
	{
		return new _0024timerDoorclosed_0024337(this).GetEnumerator();
	}

	public virtual IEnumerator timerDoorVopen()
	{
		return new _0024timerDoorVopen_0024340(this).GetEnumerator();
	}

	public virtual IEnumerator timerDoorVclosed()
	{
		return new _0024timerDoorVclosed_0024343(this).GetEnumerator();
	}

	public virtual IEnumerator removeDoor()
	{
		return new _0024removeDoor_0024346(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
