using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public class OpenCloseGarde1 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDooropen_0024358 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseGarde1 _0024self__0024359;

			public _0024(OpenCloseGarde1 self_)
			{
				_0024self__0024359 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024359.gameObject.tag = "garde1Open";
					_0024self__0024359.GetComponent<Collider>().enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal OpenCloseGarde1 _0024self__0024360;

		public _0024timerDooropen_0024358(OpenCloseGarde1 self_)
		{
			_0024self__0024360 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024360);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDoorclosed_0024361 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseGarde1 _0024self__0024362;

			public _0024(OpenCloseGarde1 self_)
			{
				_0024self__0024362 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024362.gameObject.tag = "garde1Closed";
					_0024self__0024362.Innerdoor.carving = !_0024self__0024362.enabled;
					_0024self__0024362.GetComponent<Collider>().enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal OpenCloseGarde1 _0024self__0024363;

		public _0024timerDoorclosed_0024361(OpenCloseGarde1 self_)
		{
			_0024self__0024363 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024363);
		}
	}

	public bool DoorOpen;

	public NavMeshObstacle Innerdoor;

	public AudioClip doorLjud;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (!DoorOpen && GetComponent<Animation>().IsPlaying("Garde1Open"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorLjud);
			GetComponent<Collider>().enabled = false;
			DoorOpen = true;
			gameObject.tag = "Untagged";
			Innerdoor.carving = enabled;
			StartCoroutine(timerDooropen());
		}
		if (DoorOpen && GetComponent<Animation>().IsPlaying("Garde1Close"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorLjud);
			GetComponent<Collider>().enabled = false;
			DoorOpen = false;
			gameObject.tag = "Untagged";
			StartCoroutine(timerDoorclosed());
		}
	}

	public virtual IEnumerator timerDooropen()
	{
		return new _0024timerDooropen_0024358(this).GetEnumerator();
	}

	public virtual IEnumerator timerDoorclosed()
	{
		return new _0024timerDoorclosed_0024361(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
