using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Advertisements;

namespace Larje.Ads.UnityAds
{
    public sealed class UnityAdsPlacement : IUnityAdsLoadListener, IUnityAdsShowListener, IDisposable
    {
        private bool _loaded;
        private bool _loading;
        private readonly bool _logs;
        private readonly float _retryDelay;
        private readonly string _placementId;
        private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();
        private UniTaskCompletionSource<bool> _completion;

        public bool Ready => _loaded;

        public event Action<bool> Finished;

        public UnityAdsPlacement(string placementId, float retryDelay, bool logs)
        {
            _placementId = placementId;
            _retryDelay = retryDelay;
            _logs = logs;
        }

        public void Load()
        {
            if (_loaded || _loading || string.IsNullOrEmpty(_placementId) || _lifetime.IsCancellationRequested)
            {
                return;
            }

            _loading = true;
            Log($"loading '{_placementId}'");
            Advertisement.Load(_placementId, this);
        }

        public UniTask<bool> ShowAsync(CancellationToken cancellationToken)
        {
            if (!_loaded)
            {
                return UniTask.FromResult(false);
            }

            _loaded = false;
            _completion = new UniTaskCompletionSource<bool>();
            Advertisement.Show(_placementId, this);
            return _completion.Task.AttachExternalCancellation(cancellationToken);
        }

        public void Dispose()
        {
            _lifetime.Cancel();
            _lifetime.Dispose();
        }

        public void OnUnityAdsAdLoaded(string placementId)
        {
            if (placementId == _placementId)
            {
                _loading = false;
                _loaded = true;
            }
        }

        public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
        {
            if (placementId == _placementId)
            {
                _loading = false;
                Debug.LogWarning($"UnityAdsPlacement: load failed for '{placementId}': {error} {message}");
                RetryAsync().Forget();
            }
        }

        public void OnUnityAdsShowStart(string placementId)
        {
        }

        public void OnUnityAdsShowClick(string placementId)
        {
        }

        public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
        {
            if (placementId == _placementId)
            {
                Complete(showCompletionState == UnityAdsShowCompletionState.COMPLETED, true);
            }
        }

        public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
        {
            if (placementId == _placementId)
            {
                Debug.LogWarning($"UnityAdsPlacement: show failed for '{placementId}': {error} {message}");
                Complete(false, false);
            }
        }

        private void Complete(bool rewarded, bool shown)
        {
            _completion?.TrySetResult(rewarded);
            _completion = null;
            Finished?.Invoke(shown);
            Load();
        }

        private async UniTaskVoid RetryAsync()
        {
            bool cancelled = await UniTask.Delay(TimeSpan.FromSeconds(_retryDelay), DelayType.Realtime, PlayerLoopTiming.Update, _lifetime.Token).SuppressCancellationThrow();
            if (!cancelled)
            {
                Load();
            }
        }

        private void Log(string message)
        {
            if (_logs)
            {
                Debug.Log($"UnityAdsPlacement: {message}");
            }
        }
    }
}
