using System;

namespace Core.Ads
{
    /// <summary>
    /// Offline simulated rewarded ads (Android build).
    /// Replaces Yandex rewarded ads: the reward is granted immediately
    /// with no ad, internet connection, or account.
    /// Class name kept from the original project to avoid touching bindings.
    /// </summary>
    public class YGRewardedAdsService : IRewardedAdsService
    {
        public event Action AdRewarded;

        public bool IsAvailable(string placementId)
        {
            return true;
        }

        public void Show(string placementId, Action onRewarded, Action<RewardedAdFailureReason> onFailed = null)
        {
            AdRewarded?.Invoke();
            onRewarded?.Invoke();
        }
    }
}
