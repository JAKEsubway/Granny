using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class HandObjectFalls : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024OnTriggerEnter_0024435 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal GameObject _0024temp_0024436;

			internal GameObject _0024temp2_0024437;

			internal Collider _0024other_0024438;

			internal HandObjectFalls _0024self__0024439;

			public _0024(Collider other, HandObjectFalls self_)
			{
				_0024other_0024438 = other;
				_0024self__0024439 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (_0024other_0024438.gameObject.tag == "golv")
					{
						((EnemyAIGranny)_0024self__0024439.Granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = true;
						((EnemyAIGranny)_0024self__0024439.Granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = false;
						((EnemyAIGranny)_0024self__0024439.Granny.GetComponent(typeof(EnemyAIGranny))).GrannySearching = false;
						((EnemyAIGranny)_0024self__0024439.Granny.GetComponent(typeof(EnemyAIGranny))).timerSearch = 0f;
						if ((bool)GameObject.Find("TempNavObjects(Clone)"))
						{
							GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
							_0024temp_0024436 = UnityEngine.Object.Instantiate(_0024self__0024439.spawnObject, _0024self__0024439.transform.position, _0024self__0024439.transform.rotation) as GameObject;
							_0024self__0024439.GetComponent<AudioSource>().PlayOneShot(_0024self__0024439.ObjectLjud);
							result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
							break;
						}
						if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
						{
							UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
						}
						else
						{
							_0024temp2_0024437 = UnityEngine.Object.Instantiate(_0024self__0024439.spawnObject, _0024self__0024439.transform.position, _0024self__0024439.transform.rotation) as GameObject;
							_0024self__0024439.GetComponent<AudioSource>().PlayOneShot(_0024self__0024439.ObjectLjud);
						}
					}
					else if (_0024other_0024438.gameObject.tag == "Player")
					{
						Physics.IgnoreCollision(_0024self__0024439.ParentObject.GetComponent<Collider>(), _0024other_0024438.GetComponent<CharacterController>(), ignore: true);
					}
					else if (_0024other_0024438.gameObject.tag == "resetfloor")
					{
						_0024self__0024439.ParentObject.transform.position = _0024self__0024439.objectResetPos.position;
					}
					goto IL_0284;
				case 2:
					UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
					goto IL_0284;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0284:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)result != 0;
			}
		}

		internal Collider _0024other_0024440;

		internal HandObjectFalls _0024self__0024441;

		public _0024OnTriggerEnter_0024435(Collider other, HandObjectFalls self_)
		{
			_0024other_0024440 = other;
			_0024self__0024441 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024other_0024440, _0024self__0024441);
		}
	}

	public GameObject Granny;

	public Transform spawnObject;

	public GameObject ParentObject;

	public AudioClip ObjectLjud;

	public Transform objectResetPos;

	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
		objectResetPos = GameObject.Find("ObjectResetPoint").transform;
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		return new _0024OnTriggerEnter_0024435(other, this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
