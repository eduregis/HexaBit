using UnityEngine;
using System.Collections;

namespace HexaBit.Core {
    public abstract partial class DamageableCharacter : MonoBehaviour {
        [Header("Health & Armor")]
        [SerializeField] protected int maxHealth = 100;
        [SerializeField] protected int armor = 0;

        [Header("Damage Feedback")]
        [SerializeField] protected GameObject damagePopupPrefab;

        [Header("Visual References")]
        [Tooltip("SpriteRenderer used for damage feedback and shield visuals. If left empty, it will try to find one on this object or its children.")]
        [SerializeField] protected SpriteRenderer spriteRenderer;

        [Header("Shield Visual")]
        [SerializeField] private Material shieldMaterialTemplate;
        [SerializeField] private Color defaultShieldOutlineColor = new Color(0.2f, 0.6f, 1f, 1f);
        [SerializeField] private Color defaultShieldTintColor = new Color(0.2f, 0.6f, 1f, 0.3f);

        protected int currentHealth;
        protected int currentShield = 0;
        protected Color originalColor;
        protected virtual bool ShouldDissolveOnDeath => true;

        // Shader Effects
        protected Material runtimeMaterial;
        protected Coroutine flashCoroutine;
        protected int hitFlashID;
        protected int dissolveAmountID;
        private Material shieldMaterial;
        private Material originalMaterial;

        public System.Action OnHealthChanged;
        public System.Action OnShieldChanged;

        public int GetCurrentHealth() => currentHealth;
        public int GetCurrentShield() => currentShield;
        public int GetMaxShield() => maxHealth; // Shield cap = current max HP

        protected virtual void Awake() {
            // Optional: if not assigned in the Inspector, try to find one on this object or its children
            if (spriteRenderer == null) {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
            if (spriteRenderer == null) {
                spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            }

            if (spriteRenderer != null) {
                originalColor = spriteRenderer.color;

                // Save the original material before creating the runtime instance
                originalMaterial = spriteRenderer.sharedMaterial;

                // Setup Shader
                if (spriteRenderer.material != null) {
                    runtimeMaterial = spriteRenderer.material;
                    hitFlashID = Shader.PropertyToID("_HitFlash");
                    dissolveAmountID = Shader.PropertyToID("_DissolveAmount");
                }
            } else {
                Debug.LogWarning($"{gameObject.name}: No SpriteRenderer found for DamageableCharacter visuals.");
            }
        }

        public int GetMaxHealth() {
            return maxHealth;
        }

        protected void SetHealth(int health, int armorValue) {
            maxHealth = health;
            armor = armorValue;
            currentHealth = maxHealth;
        }

        /// <summary>
        /// Adds shield up to the current max HP cap. Excess is discarded.
        /// </summary>
        public virtual void AddShield(int amount) {
            if (amount <= 0) return;
            int cap = GetMaxShield();
            currentShield = Mathf.Min(currentShield + amount, cap);
            OnShieldChanged?.Invoke();
            UpdateShieldVisual();
            Debug.Log($"{gameObject.name} gained shield. Shield: {currentShield}/{cap}");
        }

        public virtual void TakeDamage(float damage, Color? popupColor = null) {
            float effectiveDamage = damage * DamageMultiplier;
            int finalDamage = (int)Mathf.Max(1, effectiveDamage - armor);

            // Shield absorbs damage first
            int shieldAbsorbed = 0;
            if (currentShield > 0) {
                shieldAbsorbed = Mathf.Min(currentShield, finalDamage);
                currentShield -= shieldAbsorbed;
                finalDamage -= shieldAbsorbed;
                OnShieldChanged?.Invoke();
                UpdateShieldVisual();
            }

            // Remaining damage goes to HP
            if (finalDamage > 0) {
                currentHealth -= finalDamage;
            }

            // Flash Effect
            if (runtimeMaterial != null) {
                if (flashCoroutine != null) StopCoroutine(flashCoroutine);
                flashCoroutine = StartCoroutine(FlashRoutine());
            }

            // Animate taking damage (for Animator based characters)
            AnimateTakingDamage();

            // Only show popup if HP actually lost health
            if (finalDamage > 0 && damagePopupPrefab != null) {
                GameObject popup = Instantiate(damagePopupPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity, transform.parent);
                DamagePopup popupScript = popup.GetComponent<DamagePopup>();
                if (popupScript != null) {
                    popupScript.SetDamage(finalDamage, popupColor);
                }
            }

            Debug.Log($"{gameObject.name} took {finalDamage} HP damage (shield absorbed {shieldAbsorbed}). HP: {currentHealth}/{maxHealth}, Shield: {currentShield}/{GetMaxShield()}");
            OnHealthChanged?.Invoke();

            if (currentHealth <= 0) {
                Die();
                // Start dissolve after death
                if (ShouldDissolveOnDeath) {
                    StartCoroutine(DissolveRoutine());
                }
            }
        }

        protected IEnumerator FlashRoutine() {
            for (int i = 0; i < 2; i++) {
                runtimeMaterial.SetFloat(hitFlashID, 1f);
                yield return new WaitForSeconds(0.05f);
                runtimeMaterial.SetFloat(hitFlashID, 0f);
                yield return new WaitForSeconds(0.05f);
            }
            flashCoroutine = null;
        }

        protected IEnumerator DissolveRoutine() {
            if (runtimeMaterial == null) {
                Destroy(gameObject);
                yield break;
            }

            // Stop physics movement
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            if (rb != null) {
                rb.linearVelocity = Vector2.zero;
                rb.bodyType = RigidbodyType2D.Kinematic;
            }

            float duration = 0.5f;
            float timer = 0f;

            while (timer < duration) {
                timer += Time.deltaTime;
                float progress = timer / duration;
                runtimeMaterial.SetFloat(dissolveAmountID, progress * 1.1f);
                yield return null;
            }

            Destroy(gameObject);
        }

        protected void UpdateShieldVisual() {
            if (spriteRenderer == null || shieldMaterialTemplate == null) return;

            bool hasShield = currentShield > 0;

            if (hasShield) {
                if (shieldMaterial == null) {
                    // Instantiate from the template so Unity sets up _MainTex_TexelSize correctly
                    shieldMaterial = new Material(shieldMaterialTemplate);
                    shieldMaterial.SetColor("_OutlineColor", defaultShieldOutlineColor);
                    shieldMaterial.SetColor("_ShieldTintColor", defaultShieldTintColor);
                }
                spriteRenderer.material = shieldMaterial;
                runtimeMaterial = shieldMaterial; // keep hit flash working on the shield material too (needs _HitFlash in shader if you want flash to show)
            } else {
                if (originalMaterial != null) {
                    spriteRenderer.material = originalMaterial;
                    runtimeMaterial = spriteRenderer.material;
                }
            }
        }

        public virtual void Heal(float amount) {
            currentHealth = Mathf.Min(currentHealth + Mathf.RoundToInt(amount), maxHealth);
            OnHealthChanged?.Invoke();
        }

        protected abstract void AnimateTakingDamage();
        protected abstract void Die();
    }
}