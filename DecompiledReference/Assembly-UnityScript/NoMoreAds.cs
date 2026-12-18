using System;
using UnityEngine;

[Serializable]
public class NoMoreAds : MonoBehaviour
{
	public GameObject noAdsButton;

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
	}

	public virtual void PlayerHaveNoAds()
	{
		PlayerPrefs.SetInt("ADSon", 1);
		noAdsButton.SetActive(value: false);
	}

	public virtual void PlayerHaveAds()
	{
		PlayerPrefs.SetInt("ADSon", 0);
	}

	public virtual void Main()
	{
	}
}
