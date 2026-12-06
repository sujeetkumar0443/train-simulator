using Gley.MobileAds;
using Gley.MobileAds.Internal;
using GoogleMobileAds.Api;
using GoogleMobileAds.Common;
using System;
using System.Collections;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class AdsManager : MonoBehaviour
{
    public static AdsManager instance;

    private BannerView bannerViewTop, bannerViewBottom, bannerViewTopLeft, bannerViewTopRight;
    private BannerView bannerViewBottomLeft, bannerViewBottomRight, bannerViewCenter;
    private BannerView bannerViewRectangleTop, bannerViewRectangleBottom, bannerViewRectangleTopLeft, bannerViewRectangleTopRight;
    private BannerView bannerViewRectangleBottomLeft, bannerViewRectangleBottomRight, bannerViewRectangleCenter;
    private BannerView bannerViewFullAdaptiveCentre, bannerViewFullAdaptiveTop, bannerViewFullAdaptiveBottom;
    private BannerView bannerViewCustomWidthAdaptiveCentre, bannerViewCustomWidthAdaptiveTop;
    private BannerView bannerViewCustomWidthAdaptiveTopLeft, bannerViewCustomWidthAdaptiveTopRight, bannerViewCustomWidthAdaptiveBottom, bannerViewCustomWidthAdaptiveBottomLeft, bannerViewCustomWidthAdaptiveBottomRight;

    private bool bannerViewTopLoaded, bannerViewBottomLoaded, bannerViewTopLeftLoaded, bannerViewTopRightLoaded;
    private bool bannerViewBottomLeftLoaded, bannerViewBottomRightLoaded, bannerViewCenterLoaded;
    private bool bannerViewRectangleTopLoaded, bannerViewRectangleBottomLoaded, bannerViewRectangleTopLeftLoaded, bannerViewRectangleTopRightLoaded;
    private bool bannerViewRectangleBottomLeftLoaded, bannerViewRectangleBottomRightLoaded, bannerViewRectangleCenterLoaded;
    private bool bannerViewFullAdaptiveCentreLoaded, bannerViewFullAdaptiveTopLoaded, bannerViewFullAdaptiveBottomLoaded;
    private bool bannerViewCustomWidthAdaptiveCentreLoaded, bannerViewCustomWidthAdaptiveTopLoaded;
    private bool bannerViewCustomWidthAdaptiveTopLeftLoaded, bannerViewCustomWidthAdaptiveTopRightLoaded, bannerViewCustomWidthAdaptiveBottomLoaded, bannerViewCustomWidthAdaptiveBottomLeftLoaded, bannerViewCustomWidthAdaptiveBottomRightLoaded;

    private bool bannerViewTopShowing, bannerViewBottomShowing, bannerViewTopLeftShowing, bannerViewTopRightShowing;
    private bool bannerViewBottomLeftShowing, bannerViewBottomRightShowing, bannerViewCenterShowing;
    private bool bannerViewRectangleTopShowing, bannerViewRectangleBottomShowing, bannerViewRectangleTopLeftShowing, bannerViewRectangleTopRightShowing;
    private bool bannerViewRectangleBottomLeftShowing, bannerViewRectangleBottomRightShowing, bannerViewRectangleCenterShowing;
    private bool bannerViewFullAdaptiveCentreShowing, bannerViewFullAdaptiveTopShowing, bannerViewFullAdaptiveBottomShowing;
    private bool bannerViewCustomWidthAdaptiveCentreShowing, bannerViewCustomWidthAdaptiveTopShowing;
    private bool bannerViewCustomWidthAdaptiveTopLeftShowing, bannerViewCustomWidthAdaptiveTopRightShowing, bannerViewCustomWidthAdaptiveBottomShowing, bannerViewCustomWidthAdaptiveBottomLeftShowing, bannerViewCustomWidthAdaptiveBottomRightShowing;


    [SerializeField]
    string[] admobBannerIds;
    [SerializeField]
    bool ShowTestAds;
    [SerializeField]
    bool DisableAds;
    void Awake()
    {
        if (instance != this && instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        checkForAdIds();
        MobileAds.Initialize(InitializationStatus => { });
        API.Initialize();
    }
    void checkForAdIds()
    {
        if (admobBannerIds.Length > 0)
        {
            if (admobBannerIds[0] == "")
                admobBannerIds[0] = "ca-app-pub-3940256099942544/6300978111";
        }
    }
    int bannerInc = 0;
    AdRequest CreateAdRequest()
    {
        var adRequest = new AdRequest();
        //adRequest.Keywords.Add("unity-admob-sample");
        return adRequest;
    }
    BannerView showAdmobBanner(BannerView view, AdSize size, AdPosition position)
    {


        if (view != null)
        {
            view.Destroy();
            view = null;
        }

        string banId = "ca-app-pub-3940256099942544/6300978111";
        if (!ShowTestAds)
        {
            if (admobBannerIds.Length > bannerInc)
            {
                if (admobBannerIds[bannerInc] != "")
                    banId = admobBannerIds[bannerInc];
            }

            bannerInc++;
            if (bannerInc >= admobBannerIds.Length)
                bannerInc = 0;
        }
        view = new BannerView(banId, size, position);

        view.LoadAd(CreateAdRequest());
        ListenToAdEvents(view);
        return view;
    }
    void changeBannerBools(BannerView _view, bool state)
    {
        if (_view == bannerViewTop)
        {
            bannerViewTopLoaded = state;
            bannerViewTopShowing = state;
        }
        else if (_view == bannerViewTopLeft)
        {
            bannerViewTopLeftLoaded = state;
            bannerViewTopLeftShowing = state;
        }
        else if (_view == bannerViewTopRight)
        {
            bannerViewTopRightLoaded = state;
            bannerViewTopRightShowing = state;
        }
        else if (_view == bannerViewCenter)
        {
            bannerViewCenterLoaded = state;
            bannerViewCenterShowing = state;
        }
        else if (_view == bannerViewBottom)
        {
            bannerViewBottomLoaded = state;
            bannerViewBottomShowing = state;
        }
        else if (_view == bannerViewBottomLeft)
        {
            bannerViewBottomLeftLoaded = state;
            bannerViewBottomLeftShowing = state;
        }
        else if (_view == bannerViewBottomRight)
        {
            bannerViewBottomRightLoaded = state;
            bannerViewBottomRightShowing = state;
        }
        else if (_view == bannerViewRectangleTop)
        {
            bannerViewRectangleTopLoaded = state;
            bannerViewRectangleTopShowing = state;
        }
        else if (_view == bannerViewRectangleTopLeft)
        {
            bannerViewRectangleTopLeftLoaded = state;
            bannerViewRectangleTopLeftShowing = state;
        }
        else if (_view == bannerViewRectangleTopRight)
        {
            bannerViewRectangleTopRightLoaded = state;
            bannerViewRectangleTopRightShowing = state;
        }
        else if (_view == bannerViewRectangleCenter)
        {
            bannerViewRectangleCenterLoaded = state;
            bannerViewRectangleCenterShowing = state;
        }
        else if (_view == bannerViewRectangleBottom)
        {
            bannerViewRectangleBottomLoaded = state;
            bannerViewRectangleBottomShowing = state;
        }
        else if (_view == bannerViewRectangleBottomLeft)
        {
            bannerViewRectangleBottomLeftLoaded = state;
            bannerViewRectangleBottomLeftShowing = state;
        }
        else if (_view == bannerViewRectangleBottomRight)
        {
            bannerViewRectangleBottomRightLoaded = state;
            bannerViewRectangleBottomRightShowing = state;
        }
        else if (_view == bannerViewFullAdaptiveTop)
        {
            bannerViewFullAdaptiveTopLoaded = state;
            bannerViewFullAdaptiveTopShowing = state;
        }
        else if (_view == bannerViewFullAdaptiveCentre)
        {
            bannerViewFullAdaptiveCentreLoaded = state;
            bannerViewFullAdaptiveCentreShowing = state;
        }
        else if (_view == bannerViewFullAdaptiveBottom)
        {
            bannerViewFullAdaptiveBottomLoaded = state;
            bannerViewFullAdaptiveBottomShowing = state;
        }
        if (_view == bannerViewCustomWidthAdaptiveTop)
        {
            bannerViewCustomWidthAdaptiveTopLoaded = state;
            bannerViewCustomWidthAdaptiveTopShowing = state;
        }
        else if (_view == bannerViewCustomWidthAdaptiveTopLeft)
        {
            bannerViewCustomWidthAdaptiveTopLeftLoaded = state;
            bannerViewCustomWidthAdaptiveTopLeftShowing = state;
        }
        else if (_view == bannerViewCustomWidthAdaptiveTopRight)
        {
            bannerViewCustomWidthAdaptiveTopRightLoaded = state;
            bannerViewCustomWidthAdaptiveTopRightShowing = state;
        }
        else if (_view == bannerViewCustomWidthAdaptiveCentre)
        {
            bannerViewCustomWidthAdaptiveCentreLoaded = state;
            bannerViewCustomWidthAdaptiveCentreShowing = state;
        }
        else if (_view == bannerViewCustomWidthAdaptiveBottom)
        {
            bannerViewCustomWidthAdaptiveBottomLoaded = state;
            bannerViewCustomWidthAdaptiveBottomShowing = state;
        }
        else if (_view == bannerViewCustomWidthAdaptiveBottomLeft)
        {
            bannerViewCustomWidthAdaptiveBottomLeftLoaded = state;
            bannerViewCustomWidthAdaptiveBottomLeftShowing = state;
        }
        else if (_view == bannerViewCustomWidthAdaptiveBottomRight)
        {
            bannerViewCustomWidthAdaptiveBottomRightLoaded = state;
            bannerViewCustomWidthAdaptiveBottomRightShowing = state;
        }
    }
    private void ListenToAdEvents(BannerView _view)
    {

        _view.OnBannerAdLoaded += () =>
        {
            changeBannerBools(_view, true);
        };

        _view.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            changeBannerBools(_view, false);
        };

    }
    void hideAdMobBanner(BannerView view)
    {

        if (view != null)
            view.Hide();
    }
    public void showAdMobBannerTop()
    {
        if (DisableAds)
            return;
        if (!bannerViewTopLoaded)
        {
            bannerViewTop = showAdmobBanner(bannerViewTop, AdSize.Banner, AdPosition.Top);
        }
        else
        {
            if (bannerViewTop != null)
            {
                bannerViewTop.Show();
                bannerViewTopShowing = true;
            }
        }
    }
    public void showAdMobBannerBottom()
    {
        if (DisableAds)
            return;
        if (!bannerViewBottomLoaded)
        {
            bannerViewBottom = showAdmobBanner(bannerViewBottom, AdSize.Banner, AdPosition.Bottom);
        }
        else
        {
            if (bannerViewBottom != null)
            {
                bannerViewBottom.Show();
                bannerViewBottomShowing = true;
            }
        }
    }
    public void showAdMobBannerTopLeft()
    {
        if (DisableAds)
            return;
        if (!bannerViewTopLeftLoaded)
        {
            bannerViewTopLeft = showAdmobBanner(bannerViewTopLeft, AdSize.Banner, AdPosition.TopLeft);
        }
        else
        {
            if (bannerViewTopLeft != null)
            {
                bannerViewTopLeft.Show();
                bannerViewTopLeftShowing = true;
            }
        }

    }
    public void showAdMobBannerTopRight()
    {
        if (DisableAds)
            return;
        if (!bannerViewTopRightLoaded)
        {
            bannerViewTopRight = showAdmobBanner(bannerViewTopRight, AdSize.Banner, AdPosition.TopRight);
        }
        else
        {
            if (bannerViewTopRight != null)
            {
                bannerViewTopRight.Show();
                bannerViewTopRightShowing = true;
            }
        }


    }
    public void showAdMobBannerBottomLeft()
    {
        if (DisableAds)
            return;
        if (!bannerViewBottomLeftLoaded)
        {
            bannerViewBottomLeft = showAdmobBanner(bannerViewBottomLeft, AdSize.Banner, AdPosition.BottomLeft);
        }
        else
        {
            if (bannerViewBottomLeft != null)
            {
                bannerViewBottomLeft.Show();
                bannerViewBottomLeftShowing = true;
            }
        }

    }
    public void showAdMobBannerBottomRight()
    {
        if (DisableAds)
            return;
        if (!bannerViewBottomRightLoaded)
        {
            bannerViewBottomRight = showAdmobBanner(bannerViewBottomRight, AdSize.Banner, AdPosition.BottomRight);
        }
        else
        {
            if (bannerViewBottomRight != null)
            {
                bannerViewBottomRight.Show();
                bannerViewBottomRightShowing = true;
            }
        }

    }
    public void showAdMobBannerCenter()
    {
        if (DisableAds)
            return;
        if (!bannerViewCenterLoaded)
        {
            bannerViewCenter = showAdmobBanner(bannerViewCenter, AdSize.Banner, AdPosition.Center);

        }
        else
        {
            if (bannerViewCenter != null)
            {
                bannerViewCenter.Show();
                bannerViewCenterShowing = true;
            }
        }


    }
    public void showAdMobRectangleBannerTop()
    {
        if (DisableAds)
            return;
        if (!bannerViewRectangleTopLoaded)
        {
            bannerViewRectangleTop = showAdmobBanner(bannerViewRectangleTop, AdSize.MediumRectangle, AdPosition.Top);

        }
        else
        {
            if (bannerViewRectangleTop != null)
            {
                bannerViewRectangleTop.Show();
                bannerViewRectangleTopShowing = true;
            }
        }

    }
    public void showAdMobRectangleBannerBottom()
    {
        if (DisableAds)
            return;
        if (!bannerViewRectangleBottomLoaded)
        {
            bannerViewRectangleBottom = showAdmobBanner(bannerViewRectangleBottom, AdSize.MediumRectangle, AdPosition.Bottom);
        }
        else
        {
            if (bannerViewRectangleBottom != null)
            {
                bannerViewRectangleBottom.Show();
                bannerViewRectangleBottomShowing = true;
            }
        }


    }
    public void showAdMobRectangleBannerTopLeft()
    {
        if (DisableAds)
            return;
        if (!bannerViewRectangleTopLeftLoaded)
        {
            bannerViewRectangleTopLeft = showAdmobBanner(bannerViewRectangleTopLeft, AdSize.MediumRectangle, AdPosition.TopLeft);
        }
        else
        {
            if (bannerViewRectangleTopLeft != null)
            {
                bannerViewRectangleTopLeft.Show();
                bannerViewRectangleTopLeftShowing = true;
            }
        }


    }
    public void showAdMobRectangleBannerTopRight()
    {
        if (DisableAds)
            return;
        if (!bannerViewRectangleTopRightLoaded)
        {
            bannerViewRectangleTopRight = showAdmobBanner(bannerViewRectangleTopRight, AdSize.MediumRectangle, AdPosition.TopRight);
        }
        else
        {
            if (bannerViewRectangleTopRight != null)
            {
                bannerViewRectangleTopRight.Show();
                bannerViewRectangleTopRightShowing = true;
            }
        }


    }
    public void showAdMobRectangleBannerBottomLeft()
    {
        if (DisableAds)
            return;
        if (!bannerViewRectangleBottomLeftLoaded)
        {
            bannerViewRectangleBottomLeft = showAdmobBanner(bannerViewRectangleBottomLeft, AdSize.MediumRectangle, AdPosition.BottomLeft);
        }
        else
        {
            if (bannerViewRectangleBottomLeft != null)
            {
                bannerViewRectangleBottomLeft.Show();
                bannerViewRectangleBottomLeftShowing = true;
            }
        }


    }
    public void showAdMobRectangleBannerBottomRight()
    {
        if (DisableAds)
            return;
        if (!bannerViewRectangleBottomRightLoaded)
        {
            bannerViewRectangleBottomRight = showAdmobBanner(bannerViewRectangleBottomRight, AdSize.MediumRectangle, AdPosition.BottomRight);
        }
        else
        {
            if (bannerViewRectangleBottomRight != null)
            {
                bannerViewRectangleBottomRight.Show();
                bannerViewRectangleBottomRightShowing = true;
            }
        }


    }
    public void showAdMobRectangleBannerCenter()
    {
        if (DisableAds)
            return;
        if (!bannerViewRectangleCenterLoaded)
        {
            bannerViewRectangleCenter = showAdmobBanner(bannerViewRectangleCenter, AdSize.MediumRectangle, AdPosition.Center);
        }
        else
        {
            if (bannerViewRectangleCenter != null)
            {
                bannerViewRectangleCenter.Show();
                bannerViewRectangleCenterShowing = true;
            }
        }
    }
    public void showAdmobAdpativeBannerTop()
    {
        if (DisableAds)
            return;
        if (!bannerViewFullAdaptiveTopLoaded)
        {
            bannerViewFullAdaptiveTop = showAdmobBanner(bannerViewFullAdaptiveTop, AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth), AdPosition.Top);
        }
        else
        {
            if (bannerViewFullAdaptiveTop != null)
            {
                bannerViewFullAdaptiveTop.Show();
                bannerViewFullAdaptiveTopShowing = true;
            }
        }

    }
    public void showAdmobAdpativeBannerBottom()
    {
        if (DisableAds)
            return;
        if (!bannerViewFullAdaptiveBottomLoaded)
        {
            bannerViewFullAdaptiveBottom = showAdmobBanner(bannerViewFullAdaptiveBottom, AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth), AdPosition.Bottom);
        }
        else
        {
            if (bannerViewFullAdaptiveBottom != null)
            {
                bannerViewFullAdaptiveBottom.Show();
                bannerViewFullAdaptiveBottomShowing = true;
            }
        }


    }
    public void showAdmobAdpativeBannerCenter()
    {
        if (DisableAds)
            return;
        if (!bannerViewFullAdaptiveCentreLoaded)
        {
            bannerViewFullAdaptiveBottom = showAdmobBanner(bannerViewFullAdaptiveCentre, AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(AdSize.FullWidth), AdPosition.Center);

        }
        else
        {
            if (bannerViewFullAdaptiveCentre != null)
            {
                bannerViewFullAdaptiveCentre.Show();
                bannerViewFullAdaptiveCentreShowing = true;
            }
        }

    }
    public void showAdmobAdpativeBannerTopCustomWidth()
    {
        if (DisableAds)
            return;
        if (!bannerViewCustomWidthAdaptiveTopLoaded)
        {
            bannerViewCustomWidthAdaptiveTop = showAdmobBanner(bannerViewCustomWidthAdaptiveTop, AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(500), AdPosition.Top);

        }
        else
        {
            if (bannerViewCustomWidthAdaptiveTop != null)
            {
                bannerViewCustomWidthAdaptiveTop.Show();
                bannerViewCustomWidthAdaptiveTopShowing = true;
            }
        }

    }
    public void showAdmobAdpativeBannerTopLeftCustomWidth()
    {
        if (DisableAds)
            return;
        if (!bannerViewCustomWidthAdaptiveTopLeftLoaded)
        {
            bannerViewCustomWidthAdaptiveTopLeft = showAdmobBanner(bannerViewCustomWidthAdaptiveTopLeft, AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(500), AdPosition.TopLeft);


        }
        else
        {
            if (bannerViewCustomWidthAdaptiveTopLeft != null)
            {
                bannerViewCustomWidthAdaptiveTopLeft.Show();
                bannerViewCustomWidthAdaptiveTopLeftShowing = true;
            }
        }

    }
    public void showAdmobAdpativeBannerTopRightCustomWidth()
    {
        if (DisableAds)
            return;
        if (!bannerViewCustomWidthAdaptiveTopRightLoaded)
        {
            bannerViewCustomWidthAdaptiveTopRight = showAdmobBanner(bannerViewCustomWidthAdaptiveTopRight, AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(500), AdPosition.TopRight);
        }
        else
        {
            if (bannerViewCustomWidthAdaptiveTopRight != null)
            {
                bannerViewCustomWidthAdaptiveTopRight.Show();
                bannerViewCustomWidthAdaptiveTopRightShowing = true;
            }
        }

    }
    public void showAdmobAdpativeBannerBottomLeftCustomWidth()
    {
        if (DisableAds)
            return;
        if (!bannerViewCustomWidthAdaptiveBottomLeftLoaded)
        {
            bannerViewCustomWidthAdaptiveBottomLeft = showAdmobBanner(bannerViewCustomWidthAdaptiveBottomLeft, AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(500), AdPosition.BottomLeft);

        }
        else
        {
            if (bannerViewCustomWidthAdaptiveBottomLeft != null)
            {
                bannerViewCustomWidthAdaptiveBottomLeft.Show();
                bannerViewCustomWidthAdaptiveBottomLeftShowing = true;
            }
        }

    }
    public void showAdmobAdpativeBannerBottomRightCustomWidth()
    {
        if (DisableAds)
            return;
        if (!bannerViewCustomWidthAdaptiveBottomRightLoaded)
        {
            bannerViewCustomWidthAdaptiveBottomRight = showAdmobBanner(bannerViewCustomWidthAdaptiveBottomRight, AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(500), AdPosition.BottomRight);
        }
        else
        {
            if (bannerViewCustomWidthAdaptiveBottomRight != null)
            {
                bannerViewCustomWidthAdaptiveBottomRight.Show();
                bannerViewCustomWidthAdaptiveBottomRightShowing = true;
            }
        }

    }
    public void showAdmobAdpativeBannerBottomCustomWidth()
    {
        if (DisableAds)
            return;
        if (!bannerViewCustomWidthAdaptiveBottomLoaded)
        {
            bannerViewCustomWidthAdaptiveBottom = showAdmobBanner(bannerViewCustomWidthAdaptiveBottom, AdSize.GetCurrentOrientationAnchoredAdaptiveBannerAdSizeWithWidth(500), AdPosition.Bottom);
        }
        else
        {
            if (bannerViewCustomWidthAdaptiveBottom != null)
            {
                bannerViewCustomWidthAdaptiveBottom.Show();
                bannerViewCustomWidthAdaptiveBottomShowing = true;
            }
        }
    }
    public void hideAdmobTopBanner()
    {

        hideAdMobBanner(bannerViewTop);
        bannerViewTopShowing = false;
        hideAdMobBanner(bannerViewRectangleTop);
        bannerViewRectangleTopShowing = false;
        hideAdMobBanner(bannerViewFullAdaptiveTop);
        bannerViewFullAdaptiveTopShowing = false;
        hideAdMobBanner(bannerViewCustomWidthAdaptiveTop);
        bannerViewCustomWidthAdaptiveTopShowing = false;

    }
    public void hideAdmobBottomBanner()
    {
        hideAdMobBanner(bannerViewBottom);
        bannerViewBottomShowing = false;
        hideAdMobBanner(bannerViewRectangleBottom);
        bannerViewRectangleBottomShowing = false;
        hideAdMobBanner(bannerViewFullAdaptiveBottom);
        bannerViewFullAdaptiveBottomShowing = false;
        hideAdMobBanner(bannerViewCustomWidthAdaptiveBottom);
        bannerViewCustomWidthAdaptiveBottomShowing = false;
    }
    public void hideAdmobTopLeftBanner()
    {
        hideAdMobBanner(bannerViewTopLeft);
        bannerViewTopLeftShowing = false;
        hideAdMobBanner(bannerViewRectangleTopLeft);
        bannerViewRectangleTopLeftShowing = false;
        hideAdMobBanner(bannerViewCustomWidthAdaptiveTopLeft);
        bannerViewCustomWidthAdaptiveTopLeftShowing = false;
    }
    public void hideAdmobTopRightBanner()
    {
        hideAdMobBanner(bannerViewTopRight);
        bannerViewTopRightShowing = false;
        hideAdMobBanner(bannerViewRectangleTopRight);
        bannerViewRectangleTopRightShowing = false;
        hideAdMobBanner(bannerViewCustomWidthAdaptiveTopRight);
        bannerViewCustomWidthAdaptiveTopRightShowing = false;
    }
    public void hideAdmobBottomLeftBanner()
    {
        hideAdMobBanner(bannerViewBottomLeft);
        bannerViewBottomLeftShowing = false;
        hideAdMobBanner(bannerViewRectangleBottomLeft);
        bannerViewRectangleBottomLeftShowing = false;
        hideAdMobBanner(bannerViewCustomWidthAdaptiveBottomLeft);
        bannerViewCustomWidthAdaptiveBottomLeftShowing = false;
    }
    public void hideAdmobBottomRightBanner()
    {
        hideAdMobBanner(bannerViewBottomRight);
        bannerViewBottomRightShowing = false;
        hideAdMobBanner(bannerViewRectangleBottomRight);
        bannerViewRectangleBottomRightShowing = false;
        hideAdMobBanner(bannerViewCustomWidthAdaptiveBottomRight);
        bannerViewCustomWidthAdaptiveBottomRightShowing = false;
    }
    public void hideAdmobCenterBanner()
    {
        hideAdMobBanner(bannerViewCenter);
        bannerViewCenterShowing = false;
        hideAdMobBanner(bannerViewRectangleCenter);
        bannerViewRectangleCenterShowing = false;
        hideAdMobBanner(bannerViewFullAdaptiveCentre);
        bannerViewFullAdaptiveCentreShowing = false;
        hideAdMobBanner(bannerViewCustomWidthAdaptiveCentre);
        bannerViewCustomWidthAdaptiveCentreShowing = false;
    }


    public void ShowInterstitial()
    {
        if (DisableAds)
            return;
        if (API.IsInterstitialAvailable())
        {
            API.ShowInterstitial();
        }
    }
    public void adShower(int adtype)
    {

        if (Application.internetReachability == NetworkReachability.NotReachable)
            return;


        StartCoroutine(showads(adtype));
    }

    public IEnumerator showads(int adtype)
    {
        yield return new WaitForSeconds(.2f);


        if (adtype == 0)
        {

            showAdMobBannerTop();
        }

        if (adtype == 1)
        {

            showAdmobAdpativeBannerTop();
        }


        if (adtype == 2)
        {



            UnityEngine.Debug.Log(" Showing Interstitial.");


            MobileAdsManager.Instance.ShowInterstitial(OnInterstitialClosed);
        }


        if (adtype == 3)
        {

            showAdMobBannerTopLeft();
        }
    }


    private void OnInterstitialClosed()
    {
        UnityEngine.Debug.Log("Interstitial Closed. .");



    }
    public void ShowAppOpen()
    {
        if (DisableAds)
            return;
        if (API.IsAppOpenAvailable())
        {
            API.ShowAppOpen();
        }
    }

    public void ShowRewardedVideo(UnityAction<bool> callback)
    {
        if (DisableAds)
            return;
        if (API.IsRewardedVideoAvailable())
        {
            API.ShowRewardedVideo((completed) =>
            {
                // Only pass the 'completed' bool to your callback
                callback.Invoke(completed);
            });
        }
    }
    public void ShowRewardedVideo()
    {
        if (DisableAds)
            return;
        if (API.IsRewardedVideoAvailable())
        {
            API.ShowRewardedVideo(CompleteMethod);
        }
    }

    public void ShowRewardedInterstitial()
    {
        if (DisableAds)
            return;
        if (API.IsRewardedInterstitialAvailable())
        {
            API.ShowRewardedInterstitial(CompleteMethod);
        }
    }

    public void ShowRewardedInterstitial(UnityAction<bool> callback)
    {
        if (DisableAds) return;
        if (API.IsRewardedInterstitialAvailable())
        {
            // The API expects a callback with 2 parameters
            API.ShowRewardedInterstitial((completed) =>
            {
                // Only pass the 'completed' bool to your callback
                callback.Invoke(completed);
            });
        }
    }
    private void CompleteMethod(bool completed)
    {
        if (DisableAds)
            return;
        if (completed)
        {
            int levelPoints = 800;
            PlayerPrefs.SetInt("TotalCash", PlayerPrefs.GetInt("TotalCash") + levelPoints);
        }
        else
        {
            print("Missed!");
        }
    }
}