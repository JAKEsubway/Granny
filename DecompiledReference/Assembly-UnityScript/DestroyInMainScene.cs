using System;
using Boo.Lang.Runtime;
using CompilerGenerated;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class DestroyInMainScene : MonoBehaviour
{
	public virtual void Start()
	{
		if (RuntimeServices.EqualityOperator(new __DestroyInMainScene_Start_0024callable0_002415_27__(SceneManager.LoadScene), 0))
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public virtual void Main()
	{
	}
}
