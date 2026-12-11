using System;
using Core;
using UnityEngine;
using Zenject;

namespace Purchases
{
    /// <summary>
    /// Offline simulated store (Android build).
    /// Replaces Yandex Payments: tapping a paid product completes a local
    /// test purchase immediately, grants the reward through the original
    /// PurchaseSucceeded flow, and persists it via the local save system.
    /// No real money, account, or internet connection is involved.
    /// </summary>
    public class PurchaseSystem : IPurchaseSystem, IInitializable, IDisposable
    {
        private readonly LazyInject<ISaveSystem> _saveSystem;

        public PurchaseSystem(LazyInject<ISaveSystem> saveSystem)
        {
            _saveSystem = saveSystem;
        }

        public event Action<string> PurchaseSucceeded;
        public event Action<string> PurchaseFailed;

        public bool IsAvailable => true;

        public void Initialize() { }
        public void Dispose() { }

        public string GetPrice(string paymentId, string fallbackPrice)
        {
            return fallbackPrice;
        }

        public void Buy(string paymentId)
        {
            if (string.IsNullOrEmpty(paymentId))
            {
                Debug.LogWarning("Payment id is empty.");
                PurchaseFailed?.Invoke(paymentId);
                return;
            }

            Debug.Log($"[OfflineStore] Simulated purchase completed: {paymentId}");
            PurchaseSucceeded?.Invoke(paymentId);
            // Reward handlers ran synchronously above; persist immediately so
            // the purchase survives an app restart.
            _saveSystem.Value.Save();
        }

        public void RecoverPurchases()
        {
            // Nothing to recover: simulated purchases are granted and saved locally.
        }
    }
}
