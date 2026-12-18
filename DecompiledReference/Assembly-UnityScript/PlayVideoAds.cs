using System;
using Heyzap;
using UnityEngine;

[Serializable]
public class PlayVideoAds : MonoBehaviour
{
	public virtual void OnLevelWasLoaded(int level)
	{
		if (level == 0 && PlayerPrefs.GetInt("ADSon") == 0)
		{
			if (HZVideoAd.IsAvailable())
			{
				HZVideoAd.Show();
			}
			else
			{
				HZInterstitialAd.Show();
			}
		}
		Time.timeScale = 1f;
		AudioListener.volume = 1f;
	}

	public virtual void Main()
	{
	}
}
