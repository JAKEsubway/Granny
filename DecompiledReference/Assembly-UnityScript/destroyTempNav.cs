using System;
using UnityEngine;

[Serializable]
public class destroyTempNav : MonoBehaviour
{
	public virtual void Start()
	{
		UnityEngine.Object.Destroy(gameObject, 5f);
	}

	public virtual void Main()
	{
	}
}
