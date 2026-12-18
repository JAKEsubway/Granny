using System;
using System.Collections;
using Boo.Lang.Runtime;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
[RequireComponent(typeof(AnimationController))]
public class AnimationDebug : MonoBehaviour
{
	private AnimationController animationController;

	private CharacterController character;

	public virtual void Start()
	{
		character = (CharacterController)GetComponent(typeof(CharacterController));
		animationController = (AnimationController)GetComponent(typeof(AnimationController));
		if (!Application.isEditor)
		{
			UnityEngine.Object.Destroy(this);
		}
	}

	public virtual void OnGUI()
	{
		GUI.skin.font = null;
		float num = 0f;
		AnimationState animationState = null;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(animationController.animationTarget);
		while (enumerator.MoveNext())
		{
			object obj = enumerator.Current;
			if (!(obj is AnimationState))
			{
				obj = RuntimeServices.Coerce(obj, typeof(AnimationState));
			}
			AnimationState animationState2 = (AnimationState)obj;
			if (!(animationState2.weight <= num))
			{
				num = animationState2.weight;
				UnityRuntimeServices.Update(enumerator, animationState2);
				animationState = animationState2;
				UnityRuntimeServices.Update(enumerator, animationState2);
			}
		}
		Vector3 velocity = character.velocity;
		Vector3 vector = velocity;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		if ((bool)animationState)
		{
			GUI.Label(new Rect(10f, 70f, 400f, 60f), string.Format("Vel: {5}  Speed: {0:0.000}\nAnimation: {1}\n  * weight {2:0.00}  speed {3:0.00} time {4:0.00}", magnitude, animationState.name, animationState.weight, animationState.speed, animationState.normalizedTime, velocity));
		}
	}

	public virtual void Main()
	{
	}
}
