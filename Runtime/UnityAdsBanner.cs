using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Advertisements;

namespace Larje.Ads.UnityAds
{
    public sealed class UnityAdsBanner : IDisposable
    {
        private const float BANNER_HEIGHT_DP = 50f;

        private bool _loaded;
        private bool _visible;
        private bool _showing;
        private readonly float _retryDelay;
        private readonly string _placementId;
        private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();

        public bool Showing => _showing;
        public float Height => _showing ? Mathf.Max(Screen.dpi, 160f) / 160f * BANNER_HEIGHT_DP : 0f;

        public event Action Shown;
        public event Action Hidden;

        public UnityAdsBanner(string placementId, BannerPosition position, float retryDelay)
        {
            _placementId = placementId;
            _retryDelay = retryDelay;
            Advertisement.Banner.SetPosition(position);
        }

        public void Load()
        {
            if (string.IsNullOrEmpty(_placementId) || _lifetime.IsCancellationRequested)
            {
                return;
            }

            BannerLoadOptions options = new BannerLoadOptions
            {
                loadCallback = OnLoaded,
                errorCallback = OnLoadFailed
            };
            Advertisement.Banner.Load(_placementId, options);
        }

        public void Show()
        {
            _visible = true;
            if (_loaded && !_showing)
            {
                BannerOptions options = new BannerOptions
                {
                    showCallback = OnShown,
                    hideCallback = OnHidden
                };
                Advertisement.Banner.Show(_placementId, options);
            }
        }

        public void Hide()
        {
            _visible = false;
            if (_showing)
            {
                Advertisement.Banner.Hide();
                OnHidden();
            }
        }

        public void Dispose()
        {
            _lifetime.Cancel();
            _lifetime.Dispose();
        }

        private void OnLoaded()
        {
            _loaded = true;
            if (_visible)
            {
                Show();
            }
        }

        private void OnLoadFailed(string message)
        {
            Debug.LogWarning($"UnityAdsBanner: load failed for '{_placementId}': {message}");
            RetryAsync().Forget();
        }

        private void OnShown()
        {
            if (!_showing)
            {
                _showing = true;
                Shown?.Invoke();
            }
        }

        private void OnHidden()
        {
            if (_showing)
            {
                _showing = false;
                Hidden?.Invoke();
            }
        }

        private async UniTaskVoid RetryAsync()
        {
            bool cancelled = await UniTask.Delay(TimeSpan.FromSeconds(_retryDelay), DelayType.Realtime, PlayerLoopTiming.Update, _lifetime.Token).SuppressCancellationThrow();
            if (!cancelled)
            {
                Load();
            }
        }
    }
}
