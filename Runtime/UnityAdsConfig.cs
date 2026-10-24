using UnityEngine;
using UnityEngine.Advertisements;

namespace Larje.Ads.UnityAds
{
    [CreateAssetMenu(fileName = "UnityAdsConfig", menuName = "Larje/Ads/Unity Ads Config")]
    public sealed class UnityAdsConfig : ScriptableObject
    {
        [Header("Ad Units")]
        [SerializeField] private UnityAdsUnits android = new UnityAdsUnits("Banner_Android", "Interstitial_Android", "Rewarded_Android");
        [SerializeField] private UnityAdsUnits ios = new UnityAdsUnits("Banner_iOS", "Interstitial_iOS", "Rewarded_iOS");

        [Header("Interstitial")]
        [SerializeField, Min(0f)] private float interstitialCooldown = 20f;

        [Header("Banner")]
        [SerializeField] private bool useBanner = true;
        [SerializeField] private BannerPosition bannerPosition = BannerPosition.BOTTOM_CENTER;

        [Header("System")]
        [SerializeField] private bool testMode = true;
        [SerializeField, Min(1f)] private float retryDelay = 15f;
        [SerializeField] private bool logs;

        public float InterstitialCooldown => interstitialCooldown;
        public bool UseBanner => useBanner;
        public BannerPosition BannerPosition => bannerPosition;
        public bool TestMode => testMode;
        public float RetryDelay => retryDelay;
        public bool Logs => logs;

        public UnityAdsUnits CurrentUnits
        {
            get
            {
#if UNITY_IOS
                return ios;
#else
                return android;
#endif
            }
        }
    }
}
