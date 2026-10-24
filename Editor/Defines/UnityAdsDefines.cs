using Larje.Core.Editor.Defines;
using UnityEditor;

namespace Larje.Ads.UnityAds.Editor.Defines
{
    [InitializeOnLoad]
    internal static class UnityAdsDefines
    {
        static UnityAdsDefines()
        {
            OptionalDependencyDefines.Register("UnityEngine.Advertisements", "LARJE_UNITY_ADS");
        }
    }
}
