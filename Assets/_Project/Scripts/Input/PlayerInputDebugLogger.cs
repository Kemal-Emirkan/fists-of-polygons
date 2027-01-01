using UnityEngine;
using UnityEngine.InputSystem;

namespace FistsOfPolygons.Input
{
    /// <summary>
    /// Debug helper: writes every triggered action of a player to the console.
    /// Requires the PlayerInput behavior "Invoke C Sharp Events".
    /// </summary>
    [RequireComponent(typeof(PlayerInput))]
    public sealed class PlayerInputDebugLogger : MonoBehaviour
    {
        private PlayerInput _playerInput;

        private void OnEnable()
        {
            _playerInput = GetComponent<PlayerInput>();
            _playerInput.onActionTriggered += OnActionTriggered;
        }

        private void OnDisable()
        {
            if (_playerInput != null)
            {
                _playerInput.onActionTriggered -= OnActionTriggered;
            }
        }

        private void OnActionTriggered(InputAction.CallbackContext context)
        {
            if (!context.performed)
            {
                return;
            }

            Debug.Log(
                $"Player {_playerInput.playerIndex + 1} " +
                $"[{_playerInput.currentControlScheme}] " +
                $"{context.action.name}: {context.ReadValueAsObject()}",
                this);
        }
    }
}
