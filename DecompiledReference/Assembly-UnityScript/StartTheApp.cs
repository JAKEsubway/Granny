using System;
using Heyzap;
using UnityEngine;

[Serializable]
public class StartTheApp : MonoBehaviour
{
	public virtual void Start()
	{
		HeyzapAds.Start("c95c45472ac67e633446cebd21c2bb90", 0);
		HZVideoAd.Fetch();
		HZIncentivizedAd.Fetch();
	}

	public virtual void Main()
	{
	}
}
