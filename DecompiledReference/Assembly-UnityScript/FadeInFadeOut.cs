using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class FadeInFadeOut : MonoBehaviour
{
	private Material[] childMaterials;

	private float currentAlpha;

	private int fading;

	private float timeStep;

	private float blendTime;

	private float blend;

	private string colorName;

	public FadeInFadeOut()
	{
		currentAlpha = 1f;
		fading = 1;
		timeStep = 0.05f;
		blendTime = 4f;
		colorName = "_TintColor";
	}

	public virtual void Start()
	{
		Component[] componentsInChildren = GetComponentsInChildren(typeof(Renderer));
		childMaterials = new Material[Extensions.get_length((System.Array)componentsInChildren)];
		for (int i = 0; i < Extensions.get_length((System.Array)componentsInChildren); i++)
		{
			Renderer renderer = (Renderer)componentsInChildren[i];
			childMaterials[i] = renderer.material;
		}
	}

	public virtual void FadeIn()
	{
		CancelInvoke();
		fading = 1;
		blend = 0f;
		InvokeRepeating("CustomUpdate", 0f, timeStep);
	}

	public virtual void FadeOut()
	{
		CancelInvoke();
		fading = -1;
		blend = 0f;
		InvokeRepeating("CustomUpdate", 0f, timeStep);
	}

	public virtual void CustomUpdate()
	{
		blend += timeStep;
		if (fading > 0)
		{
			currentAlpha += timeStep / blendTime;
		}
		else
		{
			currentAlpha -= timeStep / blendTime;
		}
		currentAlpha = Mathf.Clamp(currentAlpha, 0f, 1f);
		for (int i = 0; i < Extensions.get_length((System.Array)childMaterials); i++)
		{
			Material material = childMaterials[i];
			Color color = material.GetColor(colorName);
			color.a = currentAlpha;
			material.SetColor(colorName, color);
		}
		if (!(blend < blendTime))
		{
			CancelInvoke();
		}
	}

	public virtual void Main()
	{
	}
}
