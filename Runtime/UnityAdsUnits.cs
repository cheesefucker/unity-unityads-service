using System;
using UnityEngine;

namespace Larje.Ads.UnityAds
{
    [Serializable]
    public sealed class UnityAdsUnits
    {
        [SerializeField] private string gameId;
        [SerializeField] private string banner;
        [SerializeField] private string interstitial;
        [SerializeField] private string rewarded;

        public string GameId => gameId;
        public string Banner => banner;
        public string Interstitial => interstitial;
        public string Rewarded => rewarded;

        public UnityAdsUnits(string banner, string interstitial, string rewarded)
        {
            this.banner = banner;
            this.interstitial = interstitial;
            this.rewarded = rewarded;
        }
    }
}
