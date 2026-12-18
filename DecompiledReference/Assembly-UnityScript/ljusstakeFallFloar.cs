using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class ljusstakeFallFloar : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024OnTriggerEnter_0024473 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal GameObject _0024temp_0024474;

			internal GameObject _0024temp2_0024475;

			internal Collider _0024other_0024476;

			internal ljusstakeFallFloar _0024self__0024477;

			public _0024(Collider other, ljusstakeFallFloar self_)
			{
				_0024other_0024476 = other;
				_0024self__0024477 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (_0024other_0024476.gameObject.tag == "golv")
					{
						((EnemyAIGranny)_0024self__0024477.Granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = true;
						((EnemyAIGranny)_0024self__0024477.Granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = false;
						((EnemyAIGranny)_0024self__0024477.Granny.GetComponent(typeof(EnemyAIGranny))).GrannySearching = false;
						((EnemyAIGranny)_0024self__0024477.Granny.GetComponent(typeof(EnemyAIGranny))).timerSearch = 0f;
						if ((bool)GameObject.Find("TempNavObjects(Clone)"))
						{
							GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
							_0024temp_0024474 = UnityEngine.Object.Instantiate(_0024self__0024477.spawnObject, _0024self__0024477.transform.position, _0024self__0024477.transform.rotation) as GameObject;
							_0024self__0024477.GetComponent<AudioSource>().PlayOneShot(_0024self__0024477.ObjectLjud);
							result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
							break;
						}
						if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
						{
							UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
						}
						else
						{
							_0024temp2_0024475 = UnityEngine.Object.Instantiate(_0024self__0024477.spawnObject, _0024self__0024477.transform.position, _0024self__0024477.transform.rotation) as GameObject;
							_0024self__0024477.GetComponent<AudioSource>().PlayOneShot(_0024self__0024477.ObjectLjud);
						}
						goto IL_01fa;
					}
					goto IL_02d8;
				case 2:
					UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
					goto IL_01fa;
				case 3:
					((CapsuleCollider)_0024self__0024477.ParentObject.GetComponent(typeof(CapsuleCollider))).enabled = false;
					((BoxCollider)_0024self__0024477.ParentObject.GetComponent(typeof(BoxCollider))).enabled = false;
					((Rigidbody)_0024self__0024477.ParentObject.GetComponent(typeof(Rigidbody))).isKinematic = true;
					_0024self__0024477.ParentObject.transform.name = _0024self__0024477.ParentObject.transform.name + "(Clone)";
					goto IL_02d8;
				case 1:
					{
						result = 0;
						break;
					}
					IL_02d8:
					YieldDefault(1);
					goto case 1;
					IL_01fa:
					((Collider)_0024self__0024477.gameObject.GetComponent(typeof(Collider))).enabled = false;
					result = (Yield(3, new WaitForSeconds(3f)) ? 1 : 0);
					break;
				}
				return (byte)result != 0;
			}
		}

		internal Collider _0024other_0024478;

		internal ljusstakeFallFloar _0024self__0024479;

		public _0024OnTriggerEnter_0024473(Collider other, ljusstakeFallFloar self_)
		{
			_0024other_0024478 = other;
			_0024self__0024479 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024other_0024478, _0024self__0024479);
		}
	}

	public GameObject Granny;

	public Transform spawnObject;

	public GameObject ParentObject;

	public AudioClip ObjectLjud;

	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		return new _0024OnTriggerEnter_0024473(other, this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
