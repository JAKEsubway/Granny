using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public class openCloseVitrindoorVRL : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDooropen_0024687 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal openCloseVitrindoorVRL _0024self__0024688;

			public _0024(openCloseVitrindoorVRL self_)
			{
				_0024self__0024688 = self_;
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
					_0024self__0024688.gameObject.tag = "vitrindoorVRLopen";
					_0024self__0024688.GetComponent<Collider>().enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal openCloseVitrindoorVRL _0024self__0024689;

		public _0024timerDooropen_0024687(openCloseVitrindoorVRL self_)
		{
			_0024self__0024689 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024689);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDoorclosed_0024690 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal openCloseVitrindoorVRL _0024self__0024691;

			public _0024(openCloseVitrindoorVRL self_)
			{
				_0024self__0024691 = self_;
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
					_0024self__0024691.gameObject.tag = "vitrindoorVRLclosed";
					_0024self__0024691.Innerdoor.carving = !_0024self__0024691.enabled;
					_0024self__0024691.GetComponent<Collider>().enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal openCloseVitrindoorVRL _0024self__0024692;

		public _0024timerDoorclosed_0024690(openCloseVitrindoorVRL self_)
		{
			_0024self__0024692 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024692);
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
		if (!DoorOpen && GetComponent<Animation>().IsPlaying("VitrindoorVRLOpen"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorLjud);
			GetComponent<Collider>().enabled = false;
			DoorOpen = true;
			gameObject.tag = "Untagged";
			Innerdoor.carving = enabled;
			StartCoroutine(timerDooropen());
		}
		if (DoorOpen && GetComponent<Animation>().IsPlaying("VitrindoorVRLClose"))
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
		return new _0024timerDooropen_0024687(this).GetEnumerator();
	}

	public virtual IEnumerator timerDoorclosed()
	{
		return new _0024timerDoorclosed_0024690(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
