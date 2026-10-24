using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using Larje.Core;
using Larje.Core.Monetization;
using Larje.Core.Saves;
using UnityEngine;
using UnityEngine.Advertisements;

namespace Larje.Ads.UnityAds
{
    public sealed class UnityAdsService : AdsServiceBase, IInitializableService, IUnityAdsInitializationListener, IDisposable
    {
        private bool _initialized;
        private bool _fullscreenShowing;
        private float _lastFullscreenTime = float.MinValue;
        private readonly UnityAdsConfig _config;
        private UnityAdsBanner _banner;
        private UnityAdsPlacement _interstitial;
        private UnityAdsPlacement _rewarded;

        public override bool Initialized => _initialized;
        public override bool InterstitialAvailable => _interstitial != null && _interstitial.Ready && CooldownPassed;
        public override bool RewardedAvailable => _rewarded != null && _rewarded.Ready;
        public override bool BannerShowing => _banner != null && _banner.Showing;
        public override float BannerHeight => _banner != null ? _banner.Height : 0f;

        private bool CooldownPassed => Time.realtimeSinceStartup - _lastFullscreenTime >= _config.InterstitialCooldown;

        public UnityAdsService(UnityAdsConfig config, ISaveService saves) : base(saves)
        {
            _config = config;
        }

        public void Initialize()
        {
            if (!Advertisement.isSupported)
            {
                Debug.LogWarning("UnityAdsService: Unity Ads is not supported on this platform");
                return;
            }

            UnityAdsUnits units = _config.CurrentUnits;
            if (string.IsNullOrEmpty(units.GameId))
            {
                Debug.LogWarning("UnityAdsService: game id is empty");
                return;
            }

            if (!Advertisement.isInitialized)
            {
                Advertisement.Initialize(units.GameId, _config.TestMode, this);
            }
        }

        public void Dispose()
        {
            NoAdsChanged -= OnNoAdsChanged;
            _banner?.Dispose();
            _interstitial?.Dispose();
            _rewarded?.Dispose();
        }

        public void OnInitializationComplete()
        {
            UnityAdsUnits units = _config.CurrentUnits;
            _interstitial = new UnityAdsPlacement(units.Interstitial, _config.RetryDelay, _config.Logs);
            _interstitial.Finished += OnFullscreenFinished;
            _interstitial.Load();

            _rewarded = new UnityAdsPlacement(units.Rewarded, _config.RetryDelay, _config.Logs);
            _rewarded.Finished += OnFullscreenFinished;
            _rewarded.Load();

            if (_config.UseBanner)
            {
                _banner = new UnityAdsBanner(units.Banner, _config.BannerPosition, _config.RetryDelay);
                _banner.Shown += NotifyBannerShown;
                _banner.Hidden += NotifyBannerHidden;
                if (!NoAds)
                {
                    _banner.Show();
                }

                _banner.Load();
            }

            NoAdsChanged += OnNoAdsChanged;
            _initialized = true;
            Debug.Log("UnityAdsService: initialized");
        }

        public void OnInitializationFailed(UnityAdsInitializationError error, string message)
        {
            Debug.LogError($"UnityAdsService: initialization failed: {error} {message}");
        }

        protected override void ShowInterstitialInternal(string placement)
        {
            if (_fullscreenShowing || !InterstitialAvailable)
            {
                return;
            }

            _fullscreenShowing = true;
            _interstitial.ShowAsync(CancellationToken.None).Forget();
        }

        protected override UniTask<bool> ShowRewardedInternal(string placement, CancellationToken cancellationToken)
        {
            if (_fullscreenShowing || !RewardedAvailable)
            {
                return UniTask.FromResult(false);
            }

            _fullscreenShowing = true;
            return _rewarded.ShowAsync(cancellationToken);
        }

        protected override bool ShowAppOpenInternal()
        {
            return false;
        }

        protected override void HideBanner()
        {
            _banner?.Hide();
        }

        private void OnFullscreenFinished(bool shown)
        {
            _fullscreenShowing = false;
            _lastFullscreenTime = Time.realtimeSinceStartup;
        }

        private void OnNoAdsChanged(bool active)
        {
            if (!active && _banner != null)
            {
                _banner.Show();
            }
        }
    }
}
