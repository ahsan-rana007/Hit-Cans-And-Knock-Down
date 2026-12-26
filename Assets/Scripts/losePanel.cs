using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class losePanel : MonoBehaviour
{
    private void OnEnable()
    {
        adMobAdsScript.intance.showInterstitialAd();
    }
}
