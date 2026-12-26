using UnityEngine;
using System.Collections;
using GoogleMobileAds.Api;
using UnityEngine.SceneManagement;
//using ChartboostSDK;

public class AdMobManager : MonoBehaviour
{
//	#if UNITY_ANDROID
//	string bannerAdId = "YOUR_ADMOB_AD_UNIT_ID";
//	string interstitialAdId = "YOUR_ADMOB_AD_UNIT_ID";
//	string rewardVideoAdId = "YOUR_ADMOB_AD_UNIT_ID";
//	#elif UNITY_IPHONE
//	string bannerAdId = "YOUR_ADMOB_AD_UNIT_ID";
//	string interstitialAdId = "YOUR_ADMOB_AD_UNIT_ID";
//	string rewardVideoAdId = "YOUR_ADMOB_AD_UNIT_ID";
//	#else

//	string interstitialAdId = "unexpected_platform";
//	string rewardVideoAdId = "unexpected_platform";
//	#endif


//	public static AdMobManager _AdMobInstance;
//	public static RewardBasedVideoAd rewardBasedVideo;
//	private static BannerView bannerView;
//	private static InterstitialAd interstitial ;
//	// Use this for initialization
//	void Awake ()
//	{
//		if (_AdMobInstance) {
//			DestroyImmediate (gameObject);
//		} else {
//			DontDestroyOnLoad (gameObject);
//			_AdMobInstance = this;
//		}
//	}

//	//void OnEnable() {
//	//// Listen to all impression-related events
//	//Chartboost.didFailToLoadInterstitial += didFailToLoadInterstitial;
//	//Chartboost.didCacheInterstitial += didCacheInterstitial;
//	//Chartboost.didFailToLoadRewardedVideo += didFailToLoadRewardedVideo;
//	//Chartboost.didCacheRewardedVideo += didCacheRewardedVideo;
//	//Chartboost.didCompleteRewardedVideo += didCompleteRewardedVideo;
//	//}

//	//void OnDisable() {
//	//// Remove event handlers
//	//Chartboost.didFailToLoadInterstitial -= didFailToLoadInterstitial;
//	//Chartboost.didCacheInterstitial -= didCacheInterstitial;
//	//Chartboost.didFailToLoadRewardedVideo -= didFailToLoadRewardedVideo;
//	//Chartboost.didCacheRewardedVideo -= didCacheRewardedVideo;
//	//Chartboost.didCompleteRewardedVideo -= didCompleteRewardedVideo;
//	//}

//	void Start ()
//	{
//		loadRewardVideo ();
//		loadInterstitial ();
//		//showBannerAd ();

//		interstitial.OnAdOpening += onInterstitialEvent;
//		interstitial.OnAdClosed += onInterstitialCloseEvent;

//		rewardBasedVideo.OnAdRewarded += onRewardedVideoEvent;

//	}
	
//	// Update is called once per frame


//	//void didCacheInterstitial(CBLocation location)
//	//{
//	//	Debug.Log ("chartboost interstitial cache");
//	//}


//	void onInterstitialEvent (object sender, System.EventArgs args)
//	{
//		print("OnAdLoaded event received.");
//		// Handle the ad loaded event.
//	}
//	void onInterstitialCloseEvent (object sender, System.EventArgs args)
//	{
//		print("OnAdLoaded event received.");
//		// Handle the ad loaded event.
//	}


//	void onRewardedVideoEvent (object sender, Reward args)
//	{
//		Debug.Log ("rewarded admob ccalled");
//		string type = args.Type;
//		double amount = args.Amount;

//		ButtonCanvas.instance.video ();
		
//	}

//	//void didCacheRewardedVideo(CBLocation location)
//	//{
//	//	Debug.Log ("chartboost rewarded video cache");
//	//}
//	//void didFailToLoadInterstitial(CBLocation location, CBImpressionError error)
//	//{
//	//	Debug.Log ("fail to load chartboost interstitial"+ error);
//	//}
//	//void didFailToLoadRewardedVideo(CBLocation location, CBImpressionError error)
//	//{
//	//	Debug.Log ("fail to load chartboost rewarded video"+ error);
//	//}

//	//void didCompleteRewardedVideo(CBLocation location, int reward)
//	//{
//	//	Debug.Log ("called chartboost");
//	//	ButtonCanvas.instance.video ();
//	//}

//	public  void loadInterstitial ()
//	{

//		interstitial = new InterstitialAd(interstitialAdId);
//		AdRequest request = new AdRequest.Builder().Build();
//		// Load the interstitial with the request.
//		interstitial.LoadAd(request);
//		//Chartboost.cacheInterstitial(CBLocation.HomeScreen);
//	}

//	public  void showInterstitial ()
//	{
		
////		if (Chartboost.hasInterstitial(CBLocation.HomeScreen)) {
////			Chartboost.showInterstitial(CBLocation.HomeScreen);
////	}
////		else 
//		if (interstitial.IsLoaded()) 
//		{            
//			interstitial.Show();
		

//		}

//			loadInterstitial ();

//	}

//	public  void loadRewardVideo ()
//	{
//		rewardBasedVideo = RewardBasedVideoAd.Instance;

//		AdRequest request = new AdRequest.Builder().Build();
//		rewardBasedVideo.LoadAd(request, rewardVideoAdId);
//		//Chartboost.cacheRewardedVideo(CBLocation.MainMenu);
//	}

//	public  void showRewardVideo ()
//	{
		
////		if (Chartboost.hasRewardedVideo(CBLocation.MainMenu)) 
////		{ 
////			Chartboost.showRewardedVideo(CBLocation.MainMenu);
////		}	
////		else 
//		if (rewardBasedVideo.IsLoaded())
//		{

//			rewardBasedVideo.Show();
//		}

//			loadRewardVideo ();

//	}

//	//public  void showBannerAd ()
//	//{
//	//		bannerView = new BannerView(bannerAdId, AdSize.Banner, AdPosition.Bottom);
//	//		AdRequest request = new AdRequest.Builder().Build();
//	//		// Load the banner with the request.
//	//		bannerView.LoadAd(request);
		
//	//	// Create an empty ad request.

//	//}

}


