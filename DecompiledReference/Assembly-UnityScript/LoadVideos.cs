using System;
using Heyzap;
using UnityEngine;

[Serializable]
public class LoadVideos : MonoBehaviour
{
	public virtual void Start()
	{
		HZVideoAd.Fetch();
		HZIncentivizedAd.Fetch();
		AudioListener.volume = 1f;
		AudioListener.pause = false;
	}

	public virtual void Main()
	{
	}
}
