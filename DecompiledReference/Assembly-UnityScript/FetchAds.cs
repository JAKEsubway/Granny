using System;
using Heyzap;
using UnityEngine;

[Serializable]
public class FetchAds : MonoBehaviour
{
	public virtual void Start()
	{
		HZVideoAd.Fetch();
		HZIncentivizedAd.Fetch();
	}

	public virtual void Main()
	{
	}
}
