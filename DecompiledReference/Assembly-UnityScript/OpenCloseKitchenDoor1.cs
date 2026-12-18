using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public class OpenCloseKitchenDoor1 : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDooropen_0024364 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseKitchenDoor1 _0024self__0024365;

			public _0024(OpenCloseKitchenDoor1 self_)
			{
				_0024self__0024365 = self_;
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
					_0024self__0024365.gameObject.tag = "kitchenDoor1Open";
					_0024self__0024365.GetComponent<Collider>().enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal OpenCloseKitchenDoor1 _0024self__0024366;

		public _0024timerDooropen_0024364(OpenCloseKitchenDoor1 self_)
		{
			_0024self__0024366 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024366);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024timerDoorclosed_0024367 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal OpenCloseKitchenDoor1 _0024self__0024368;

			public _0024(OpenCloseKitchenDoor1 self_)
			{
				_0024self__0024368 = self_;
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
					_0024self__0024368.gameObject.tag = "kitchenDoor1Closed";
					_0024self__0024368.Innerdoor.carving = !_0024self__0024368.enabled;
					_0024self__0024368.GetComponent<Collider>().enabled = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					result = 0;
					break;
				}
				return (byte)result != 0;
			}
		}

		internal OpenCloseKitchenDoor1 _0024self__0024369;

		public _0024timerDoorclosed_0024367(OpenCloseKitchenDoor1 self_)
		{
			_0024self__0024369 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024369);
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
		if (!DoorOpen && GetComponent<Animation>().IsPlaying("KitchenDoor1Open"))
		{
			GetComponent<AudioSource>().PlayOneShot(doorLjud);
			GetComponent<Collider>().enabled = false;
			DoorOpen = true;
			gameObject.tag = "Untagged";
			Innerdoor.carving = enabled;
			StartCoroutine(timerDooropen());
		}
		if (DoorOpen && GetComponent<Animation>().IsPlaying("KitchenDoor1Close"))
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
		return new _0024timerDooropen_0024364(this).GetEnumerator();
	}

	public virtual IEnumerator timerDoorclosed()
	{
		return new _0024timerDoorclosed_0024367(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
