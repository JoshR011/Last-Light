using UnityEngine;
using UnityEngine.InputSystem;

namespace NavKeypad
{
    // Claim the click before the inventory checks for consumable use in its Update.
    [DefaultExecutionOrder(-15)]
    public class KeypadInteractionFPV : MonoBehaviour
    {
        private static KeypadInteractionFPV clickOwner;
        private Camera view;
        private int interactionLayers;

        internal static bool ConsumingClick => clickOwner != null;

        private void Awake()
        {
            if (!TryGetComponent(out view)) view = Camera.main;
            interactionLayers = Physics.DefaultRaycastLayers & ~LayerMask.GetMask("Player", "PlayerWorldModel", "Weapon", "PlayerBullet");
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            bool pressed = mouse != null && mouse.leftButton.wasPressedThisFrame;
            if (pressed || mouse == null || !mouse.leftButton.isPressed)
            {
                ReleaseClick();
            }

            if (!pressed || view == null || Time.timeScale <= 0f || InventoryManager.IsInventoryOpen) return;

            Ray ray = Cursor.lockState == CursorLockMode.Locked
                ? view.ViewportPointToRay(new Vector3(0.5f, 0.5f))
                : view.ScreenPointToRay(mouse.position.ReadValue());
            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, interactionLayers, QueryTriggerInteraction.Collide) &&
                hit.collider.TryGetComponent(out KeypadButton key) && key.isActiveAndEnabled)
            {
                // Keep the click claimed until release so a held trigger cannot start firing as the aim moves away.
                clickOwner = this;
                key.PressButton();
            }
        }

        private void OnDisable() => ReleaseClick();

        private void ReleaseClick()
        {
            if (clickOwner == this) clickOwner = null;
        }
    }
}
