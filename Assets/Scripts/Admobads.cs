using System;
using UnityEngine;
using GoogleMobileAds.Api;
using UnityEngine.Scripting;

public class Admobads : MonoBehaviour
{

    //-------------------------------------------------------Original ad Units-----------------------------------------------------------//

    readonly string Banner = "ca-app-pub-5723481384418532/9722052900";
    readonly string Interstitial = "ca-app-pub-5723481384418532/8159535701";
    readonly string Rewardvideo = "ca-app-pub-5723481384418532/5533372364";
    readonly string Interstitialagain = "ca-app-pub-5723481384418532/6846454037";
    readonly string Rewardvideoagain = "ca-app-pub-5723481384418532/3156644551";


    //-------------------------------------------------------Test Ad units----------------------------------------------------------------//

    //readonly string Banner = "ca-app-pub-3940256099942544/6300978111";
    //readonly string Rewardvideo = "ca-app-pub-3940256099942544/5224354917";
    //readonly string Interstitial = "ca-app-pub-3940256099942544/1033173712";
    //readonly string Interstitialagain = "ca-app-pub-3940256099942544/1033173712";
    //readonly string Rewardvideoagain = "ca-app-pub-3940256099942544/5224354917";

    public GameObject cbtn, hbtn, rbtn, adfree, cb, hb, af, unavil, ua;
    int ad = 0, x;
    int r;
    bool loded = true;

    private BannerView bannerView;
    private InterstitialAd interstitialAd;
    private InterstitialAd interstitialView2;
    private RewardedAd rewardedAd;

    private void Awake()
    {
        PlayerPrefs.GetInt("ads", 0);
    }
    public void Noads()
    {
        r = 3;
        PlayerPrefs.SetInt("ads", r);
        // Debug.Log(r);
    }
    public void Addingvid(int av)
    {
        if (av == 1) { x = 1; ShowRewardedAd(); }
        if (av == 2) { x = 2; ShowRewardedAd(); }
        if (av == 3) { x = 3; ShowRewardedAd(); }

    }

    public void Start()
    {
        // ad = 1; r = 1;
        r = PlayerPrefs.GetInt("ads");
        if (r == 3)
        {
            cbtn.SetActive(false); hbtn.SetActive(false); rbtn.SetActive(false); adfree.SetActive(false); unavil.SetActive(false);
            cb.SetActive(false); hb.SetActive(false); af.SetActive(false); ua.SetActive(false);
        }

        if (r != 3)
        {
            // Initialize the Google Mobile Ads SDK.
            MobileAds.RaiseAdEventsOnUnityMainThread = true;
            MobileAds.Initialize(initStatus => { });

            LoadBannerAd();
            LoadInterstitialAd();
            LoadRewardedAd();
        }

    }

    //------------------------------------------------------------- BANNER AD ------------------------------------------------------//

    #region Banner AD

    public void LoadBannerAd()
    {
        //create a banner
        CreateBannerView();

        //listen to banner events
        ListenToBannerEvents();

        //load the banner
        if (bannerView == null)
        {
            CreateBannerView();
        }

        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob");

        print("Loading banner Ad !!");
        bannerView.LoadAd(adRequest);//show the banner on the screen
    }
    void CreateBannerView()
    {

        if (bannerView != null)
        {
            DestroyBannerAd();
        }
        bannerView = new BannerView(Banner, AdSize.Banner, AdPosition.Bottom);
    }
    void ListenToBannerEvents()
    {
        bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner view loaded an ad with response : " + bannerView.GetResponseInfo());
        };
        // Raised when an ad fails to load into the banner view.
        bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogError("Banner view failed to load an ad with error : " + error);
        };
        // Raised when the ad is estimated to have earned money.
        bannerView.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log("Banner view paid {0} {1}." + adValue.Value + adValue.CurrencyCode);
        };
        // Raised when an impression is recorded for an ad.
        bannerView.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Banner view recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        bannerView.OnAdClicked += () =>
        {
            Debug.Log("Banner view was clicked.");
        };
        // Raised when an ad opened full screen content.
        bannerView.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Banner view full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        bannerView.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Banner view full screen content closed.");
        };
    }
    public void DestroyBannerAd()
    {

        if (bannerView != null)
        {
            print("Destroying banner Ad");
            bannerView.Destroy();
            bannerView = null;
        }
    }
    #endregion



    //----------------------------------------------------------- INTERSTITIAL ADS --------------------------------------------------//

    #region Interstitial

    public void LoadInterstitialAd()
    {

        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }
        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob");

        InterstitialAd.Load(Interstitial, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                print("Interstitial ad failed to load" + error);
                return;
            }

            print("Interstitial ad loaded !!" + ad.GetResponseInfo());

            interstitialAd = ad;
            InterstitialEvent(interstitialAd);
        });

    }
    public void ShowInterstitialAd()
    {
        if (r != 3)
        {
            if (interstitialAd != null && interstitialAd.CanShowAd())
            {
                interstitialAd.Show();
            }
            else
            {
                print("Intersititial ad not ready!!");
            }
        }

    }

    public void InterstitialEvent(InterstitialAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log("Interstitial ad paid {0} {1}." +
                adValue.Value +
                adValue.CurrencyCode);
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Interstitial ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Interstitial ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Interstitial ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad full screen content closed.");
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content " +
                           "with error : " + error);
        };
    }

    #endregion

    //------------------------------------------------------------- REWARDED ADS -------------------------------------------------------//

    #region Rewarded AD

    public void LoadRewardedAd()
    {

        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }
        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob");

        RewardedAd.Load(Rewardvideo, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                print("Rewarded failed to load" + error);
                return;
            }

            print("Rewarded ad loaded !!");
            rewardedAd = ad;
            RewardedAdEvents(rewardedAd);
        });
    }
    public void ShowRewardedAd()
    {
        if (r != 3)
        {
            if (rewardedAd != null && rewardedAd.CanShowAd())
            {
                rewardedAd.Show((Reward reward) =>
                {
                    print("Give reward to player !!");
                    ad = 7;
                    if (ad == 7 && x == 1) { FindAnyObjectByType<Progressdata>().Addcoins(1); }
                    if (ad == 7 && x == 2) { FindAnyObjectByType<Progressdata>().Addhints(2); }
                    if (ad == 7 && x == 3) { FindAnyObjectByType<Firstmenu>().Unlocking(); }
                });
            }
            else
            {
                print("Rewarded ad not ready");
                unavil.SetActive(true);
                ua.SetActive(true);
            }
        }


    }

    public void RewardedAdEvents(RewardedAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log("Rewarded ad paid {0} {1}." +
                adValue.Value +
                adValue.CurrencyCode);
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Rewarded ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Rewarded ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Rewarded ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded ad full screen content closed.");
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Rewarded ad failed to open full screen content " +
                           "with error : " + error);
        };
    }

    #endregion



    public void RewardAfterAd()
    {
        if (ad == 7 && x == 1) { FindAnyObjectByType<Progressdata>().Addcoins(1); }
        if (ad == 7 && x == 2) { FindAnyObjectByType<Progressdata>().Addhints(2); }
        if (ad == 7 && x == 3) { FindAnyObjectByType<Firstmenu>().Unlocking(); }

    }

    //public void Addingvid(int av)
    //{


    //}

    //public void ShowInterstitialAd()
    //{


    //}
}
