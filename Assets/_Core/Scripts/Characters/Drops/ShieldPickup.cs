using UnityEngine;
using UnityEngine.Events;

namespace HexaBit.Core {
    public class ShieldPickup : PickupBase {
        [Header("Reward")]
        [Tooltip("Amount of shield granted on pickup.")]
        [SerializeField] private int shieldAmount = 20;

        [Header("Events")]
        public UnityEvent OnPickUpEvent;

        public void Setup() {
            isCollected = false;
            isKnockbackActive = false;
            isAttracted = false;
            knockbackTimer = 0f;
            targetHeroController = null;
            targetHeroTransform = null;

            gameObject.SetActive(true);
        }

        protected override void OnCollect() {
            if (targetHeroController != null) {
                targetHeroController.AddShield(shieldAmount);
                OnPickUpEvent?.Invoke();
                Debug.Log($"[ShieldPickup] Granted {shieldAmount} shield.");
            }
        }
    }
}