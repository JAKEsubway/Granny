using System;
using System.Collections;
using Boo.Lang.Runtime;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class OrbGizmo : MonoBehaviour
{
	public virtual void Start()
	{
		MonoBehaviour.print("Orb count: " + transform.childCount);
	}

	public virtual void OnDrawGizmos()
	{
		if (!enabled)
		{
			return;
		}
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(this.transform);
		while (enumerator.MoveNext())
		{
			object obj = enumerator.Current;
			if (!(obj is Transform))
			{
				obj = RuntimeServices.Coerce(obj, typeof(Transform));
			}
			Transform transform = (Transform)obj;
			Gizmos.DrawIcon(transform.position, "particleGizmo.tif");
			UnityRuntimeServices.Update(enumerator, transform);
		}
	}

	public virtual void Main()
	{
	}
}
