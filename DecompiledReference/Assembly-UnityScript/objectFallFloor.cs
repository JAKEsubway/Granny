using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class objectFallFloor : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024OnTriggerEnter_0024480 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal GameObject _0024temp_0024481;

			internal GameObject _0024temp2_0024482;

			internal Collider _0024other_0024483;

			internal objectFallFloor _0024self__0024484;

			public _0024(Collider other, objectFallFloor self_)
			{
				_0024other_0024483 = other;
				_0024self__0024484 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (_0024other_0024483.gameObject.tag == "golv" && !_0024self__0024484.touchGround)
					{
						_0024self__0024484.touchGround = true;
						((EnemyAIGranny)_0024self__0024484.Granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = true;
						((EnemyAIGranny)_0024self__0024484.Granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = false;
						((EnemyAIGranny)_0024self__0024484.Granny.GetComponent(typeof(EnemyAIGranny))).GrannySearching = false;
						((EnemyAIGranny)_0024self__0024484.Granny.GetComponent(typeof(EnemyAIGranny))).timerSearch = 0f;
						if ((bool)GameObject.Find("TempNavObjects(Clone)"))
						{
							GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
							_0024temp_0024481 = UnityEngine.Object.Instantiate(_0024self__0024484.spawnObject, _0024self__0024484.transform.position, _0024self__0024484.transform.rotation) as GameObject;
							_0024self__0024484.GetComponent<AudioSource>().PlayOneShot(_0024self__0024484.ObjectLjud);
							result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
							break;
						}
						if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
						{
							UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
						}
						else
						{
							_0024temp2_0024482 = UnityEngine.Object.Instantiate(_0024self__0024484.spawnObject, _0024self__0024484.transform.position, _0024self__0024484.transform.rotation) as GameObject;
							_0024self__0024484.GetComponent<AudioSource>().PlayOneShot(_0024self__0024484.ObjectLjud);
						}
						goto IL_0216;
					}
					goto IL_02cf;
				case 2:
					UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
					goto IL_0216;
				case 3:
					((Collider)_0024self__0024484.ParentObject.GetComponent(typeof(Collider))).enabled = false;
					((Rigidbody)_0024self__0024484.ParentObject.GetComponent(typeof(Rigidbody))).isKinematic = true;
					_0024self__0024484.ParentObject.transform.name = _0024self__0024484.ParentObject.transform.name + "(Clone)";
					goto IL_02cf;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0216:
					((Collider)_0024self__0024484.gameObject.GetComponent(typeof(Collider))).enabled = false;
					result = (Yield(3, new WaitForSeconds(3f)) ? 1 : 0);
					break;
					IL_02cf:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal Collider _0024other_0024485;

		internal objectFallFloor _0024self__0024486;

		public _0024OnTriggerEnter_0024480(Collider other, objectFallFloor self_)
		{
			_0024other_0024485 = other;
			_0024self__0024486 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024other_0024485, _0024self__0024486);
		}
	}

	public GameObject Granny;

	public Transform spawnObject;

	public GameObject ParentObject;

	public AudioClip ObjectLjud;

	public bool touchGround;

	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		return new _0024OnTriggerEnter_0024480(other, this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
