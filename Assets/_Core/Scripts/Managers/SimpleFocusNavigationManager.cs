using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

namespace HexaBit.Core {
    public class SimpleFocusNavigationManager : MonoBehaviour {
        [Header("Buttons")]
        [Tooltip("All navigable buttons in this screen. The manager moves focus between them based on screen position.")]
        [SerializeField] private List<NavigableButton> buttons = new List<NavigableButton>();

        [Header("Initial Focus")]
        [Tooltip("Index of the button that should receive focus when the scene starts. -1 = first button.")]
        [SerializeField] private int initialButtonIndex = 0;

        [Header("Navigation")]
        [Tooltip("If true, pressing Esc / Circle (O) / B calls NavigationCoordinator.GoBack().")]
        [SerializeField] private bool allowBackOnCancel = true;

        [Tooltip("Minimum stick magnitude to trigger navigation.")]
        [SerializeField] private float stickThreshold = 0.5f;

        [Tooltip("If true, holding the stick/direction will repeat navigation. Otherwise only on press.")]
        [SerializeField] private bool allowRepeat = true;

        [Tooltip("Time in seconds before repeating navigation while holding.")]
        [SerializeField] private float repeatDelay = 0.35f;

        private NavigableButton currentButton;
        private Vector2 lastNavInput;
        private float repeatTimer;

        private void Start() {
            // Disable Unity automatic navigation on all managed buttons; this manager drives focus explicitly.
            foreach (var btn in buttons) {
                if (btn == null) continue;
                if (btn.Button != null) {
                    var nav = btn.Button.navigation;
                    nav.mode = Navigation.Mode.None;
                    btn.Button.navigation = nav;
                }
            }

            if (buttons.Count > 0) {
                int index = initialButtonIndex >= 0 && initialButtonIndex < buttons.Count ? initialButtonIndex : 0;
                StartCoroutine(SelectInitialNextFrame(buttons[index]));
            }
        }

        private IEnumerator SelectInitialNextFrame(NavigableButton initial) {
            // Wait two frames so layout and the EventSystem input module are ready
            yield return null;
            yield return null;

            if (initial != null && initial.Button != null && EventSystem.current != null) {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(initial.Button.gameObject);
            }
        }

        private void Update() {
            HandleBack();

            Vector2 nav = ReadNavigationInput();
            if (nav.magnitude < stickThreshold) {
                lastNavInput = Vector2.zero;
                repeatTimer = 0f;
                return;
            }

            // Normalize to a cardinal direction
            Vector2 direction = GetCardinalDirection(nav);
            if (direction == Vector2.zero) return;

            bool shouldMove = false;

            if (direction != lastNavInput) {
                // New direction pressed
                shouldMove = true;
                repeatTimer = repeatDelay;
            } else if (allowRepeat) {
                repeatTimer -= Time.unscaledDeltaTime;
                if (repeatTimer <= 0f) {
                    shouldMove = true;
                    repeatTimer = repeatDelay;
                }
            }

            lastNavInput = direction;

            if (shouldMove) {
                MoveFocus(direction);
            }
        }

        private void HandleBack() {
            if (!allowBackOnCancel) return;

            bool backPressed = false;

            if (Keyboard.current != null) {
                if (Keyboard.current.escapeKey.wasPressedThisFrame || Keyboard.current.backspaceKey.wasPressedThisFrame) {
                    backPressed = true;
                }
            }

            if (Gamepad.current != null) {
                if (Gamepad.current.buttonEast.wasPressedThisFrame) {
                    backPressed = true;
                }
            }

            if (backPressed) {
                if (NavigationCoordinator.Instance != null) {
                    NavigationCoordinator.Instance.GoBack();
                } else {
                    Debug.LogError("SimpleFocusNavigationManager: NavigationCoordinator not found.");
                }
            }
        }

        private Vector2 ReadNavigationInput() {
            Vector2 input = Vector2.zero;

            if (Keyboard.current != null) {
                if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) input.y += 1f;
                if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) input.y -= 1f;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input.x += 1f;
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input.x -= 1f;
            }

            if (Gamepad.current != null) {
                Vector2 stick = Gamepad.current.leftStick.ReadValue();
                if (stick.magnitude > input.magnitude) input = stick;

                Vector2 dpad = Gamepad.current.dpad.ReadValue();
                if (dpad.magnitude > input.magnitude) input = dpad;
            }

            return input;
        }

        private Vector2 GetCardinalDirection(Vector2 input) {
            if (Mathf.Abs(input.x) > Mathf.Abs(input.y)) {
                return input.x > 0 ? Vector2.right : Vector2.left;
            } else {
                return input.y > 0 ? Vector2.up : Vector2.down;
            }
        }

        private void MoveFocus(Vector2 direction) {
            if (buttons.Count == 0) return;

            NavigableButton from = GetCurrentFocusedButton();
            if (from == null) {
                // Fallback: focus first button
                StartCoroutine(SelectInitialNextFrame(buttons[0]));
                return;
            }

            NavigableButton best = FindBestNeighbor(from, direction);
            if (best != null && best != from && best.Button != null && EventSystem.current != null) {
                EventSystem.current.SetSelectedGameObject(null);
                EventSystem.current.SetSelectedGameObject(best.Button.gameObject);
            }
        }

        private NavigableButton GetCurrentFocusedButton() {
            if (EventSystem.current == null) return null;
            GameObject selected = EventSystem.current.currentSelectedGameObject;
            if (selected == null) return null;

            foreach (var btn in buttons) {
                if (btn != null && btn.Button != null && btn.Button.gameObject == selected) {
                    return btn;
                }
            }
            return null;
        }

        private NavigableButton FindBestNeighbor(NavigableButton from, Vector2 direction) {
            Vector2 fromPos = GetButtonPosition(from);
            NavigableButton best = null;
            float bestScore = float.MaxValue;

            foreach (var candidate in buttons) {
                if (candidate == null || candidate == from) continue;
                if (candidate.Button == null) continue;
                if (!candidate.Button.gameObject.activeInHierarchy) continue;

                Vector2 candidatePos = GetButtonPosition(candidate);
                Vector2 delta = candidatePos - fromPos;

                // Must be in the requested direction (with a small tolerance for alignment)
                float dot = Vector2.Dot(delta, direction);
                if (dot <= 0.01f) continue;

                // Prefer buttons aligned with the direction; penalize perpendicular offset
                Vector2 perpendicular = new Vector2(-direction.y, direction.x);
                float perpOffset = Mathf.Abs(Vector2.Dot(delta, perpendicular));

                float score = dot + perpOffset * 2f;
                if (score < bestScore) {
                    bestScore = score;
                    best = candidate;
                }
            }

            return best;
        }

        private Vector2 GetButtonPosition(NavigableButton button) {
            RectTransform rect = button.GetComponent<RectTransform>();
            if (rect == null) return Vector2.zero;
            return rect.position;
        }
    }
}