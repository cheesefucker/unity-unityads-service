using Larje.Core.Zenject;
using UnityEngine;
using Zenject;

namespace Larje.Ads.UnityAds.Zenject
{
    [CreateAssetMenu(fileName = "UnityAdsInstaller", menuName = "Larje/Ads/Unity Ads Installer")]
    public sealed class UnityAdsInstaller : ScriptableObjectInstaller<UnityAdsInstaller>
    {
        [SerializeField] private UnityAdsConfig config;

        public override void InstallBindings()
        {
            Container.BindInstance(config);
            Container.BindLarjeAdsProvider<UnityAdsService>();
        }
    }
}
