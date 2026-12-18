using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public class openCloseVitrindoorL : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDooropen_0024675 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal openCloseVitrindoorL _0024self__0024676;

			public _0024(openCloseVitrindoorL self_)
			{
				_0024self__0024676 = self_;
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
					_0024self__0024676.gameObject.tag = "vitrindoorLopen";
					_0024self__0024676.GetComponent<Collider>().enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal openCloseVitrindoorL _0024self__0024677;

		public _0024timerDooropen_0024675(openCloseVitrindoorL self_)
		{
			_0024self__0024677 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024677);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDoorclosed_0024678 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal openCloseVitrindoorL _0024self__0024679;

			public _0024(openCloseVitrindoorL self_)
			{
				_0024self__0024679 = self_;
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
					_0024self__0024679.gameObject.tag = "vitrindoorLclosed";
					_0024self__0024679.Innerdoor.carving = !_0024self__0024679.enabled;
					_0024self__0024679.GetComponent<Collider>().enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal openCloseVitrindoorL _0024self__0024680;

		public _0024timerDoorclosed_0024678(openCloseVitrindoorL self_)
		{
			_0024self__0024680 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024680);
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
		if (!DoorOpen && GetComponent<Animation>().IsPlaying("VitrindoorHallLOpen"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorLjud);
			GetComponent<Collider>().enabled = false;
			DoorOpen = true;
			gameObject.tag = "Untagged";
			Innerdoor.carving = enabled;
			StartCoroutine(timerDooropen());
		}
		if (DoorOpen && GetComponent<Animation>().IsPlaying("VitrindoorHallLClose"))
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
		return new _0024timerDooropen_0024675(this).GetEnumerator();
	}

	public virtual IEnumerator timerDoorclosed()
	{
		return new _0024timerDoorclosed_0024678(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
