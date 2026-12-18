using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class objectsFallFloorTavla : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _0024OnTriggerEnter_0024487 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal GameObject _0024temp_0024488;

			internal GameObject _0024temp2_0024489;

			internal Collider _0024other_0024490;

			internal objectsFallFloorTavla _0024self__0024491;

			public _0024(Collider other, objectsFallFloorTavla self_)
			{
				_0024other_0024490 = other;
				_0024self__0024491 = self_;
			}

			public override bool MoveNext()
			{
				int result;
				switch (_state)
				{
				default:
					if (_0024other_0024490.gameObject.tag == "golv")
					{
						((EnemyAIGranny)_0024self__0024491.Granny.GetComponent(typeof(EnemyAIGranny))).grannyHearObject = true;
						((EnemyAIGranny)_0024self__0024491.Granny.GetComponent(typeof(EnemyAIGranny))).startTimerSearch = false;
						((EnemyAIGranny)_0024self__0024491.Granny.GetComponent(typeof(EnemyAIGranny))).GrannySearching = false;
						((EnemyAIGranny)_0024self__0024491.Granny.GetComponent(typeof(EnemyAIGranny))).timerSearch = 0f;
						if ((bool)GameObject.Find("TempNavObjects(Clone)"))
						{
							GameObject.Find("TempNavObjects(Clone)").transform.name = "TempNavObjects(Clone)Old";
							_0024temp_0024488 = UnityEngine.Object.Instantiate(_0024self__0024491.spawnObject, _0024self__0024491.transform.position, _0024self__0024491.transform.rotation) as GameObject;
							_0024self__0024491.GetComponent<AudioSource>().clip = _0024self__0024491.ObjectLjud[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024491.ObjectLjud))];
							_0024self__0024491.GetComponent<AudioSource>().Play();
							result = (Yield(2, new WaitForSeconds(0.5f)) ? 1 : 0);
							break;
						}
						if ((bool)GameObject.Find("TempNavObjects(Clone)Old"))
						{
							UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
						}
						else
						{
							_0024temp2_0024489 = UnityEngine.Object.Instantiate(_0024self__0024491.spawnObject, _0024self__0024491.transform.position, _0024self__0024491.transform.rotation) as GameObject;
						}
						goto IL_0206;
					}
					goto IL_0271;
				case 2:
					UnityEngine.Object.Destroy(GameObject.Find("TempNavObjects(Clone)Old"));
					goto IL_0206;
				case 3:
					((Collider)_0024self__0024491.ParentObject.GetComponent(typeof(Collider))).enabled = false;
					((Rigidbody)_0024self__0024491.ParentObject.GetComponent(typeof(Rigidbody))).isKinematic = true;
					_0024self__0024491.nameIt();
					goto IL_0271;
				case 1:
					{
						result = 0;
						break;
					}
					IL_0271:
					YieldDefault(1);
					goto case 1;
					IL_0206:
					result = (Yield(3, new WaitForSeconds(6f)) ? 1 : 0);
					break;
				}
				return (byte)result != 0;
			}
		}

		internal Collider _0024other_0024492;

		internal objectsFallFloorTavla _0024self__0024493;

		public _0024OnTriggerEnter_0024487(Collider other, objectsFallFloorTavla self_)
		{
			_0024other_0024492 = other;
			_0024self__0024493 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024other_0024492, _0024self__0024493);
		}
	}

	public GameObject Granny;

	public Transform spawnObject;

	public GameObject ParentObject;

	public AudioClip[] ObjectLjud;

	public bool notMore;

	public virtual void Start()
	{
		Granny = GameObject.Find("GrannyParent");
	}

	public virtual IEnumerator OnTriggerEnter(Collider other)
	{
		return new _0024OnTriggerEnter_0024487(other, this).GetEnumerator();
	}

	public virtual void nameIt()
	{
		if (!notMore)
		{
			notMore = true;
			ParentObject.transform.name = ParentObject.transform.name + "(Clone)";
		}
	}

	public virtual void Main()
	{
	}
}
