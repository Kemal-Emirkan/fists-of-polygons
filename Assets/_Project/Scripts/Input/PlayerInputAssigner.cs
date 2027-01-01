using UnityEngine;
using UnityEngine.InputSystem;

namespace FistsOfPolygons.Input
{
    /// <summary>
    /// Selects which control scheme a player uses.
    /// </summary>
    public enum PlayerControlChoice
    {
        Auto,
        KeyboardLeft,
        KeyboardRight,
        Gamepad
    }

    /// <summary>
    /// Creates one <see cref="PlayerInput"/> per player at start and pairs it
    /// with a control scheme and a device. This is the only place that knows
    /// about device types, all other code reads actions only.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerInputAssigner : MonoBehaviour
    {
        private const int PlayerCount = 2;
        private const string KeyboardLeftScheme = "KeyboardLeft";
        private const string KeyboardRightScheme = "KeyboardRight";
        private const string GamepadScheme = "Gamepad";

        [SerializeField] private PlayerInput _playerInputPrefab;
        [SerializeField] private PlayerControlChoice _player1Choice = PlayerControlChoice.Auto;
        [SerializeField] private PlayerControlChoice _player2Choice = PlayerControlChoice.Auto;

        private readonly PlayerInput[] _players = new PlayerInput[PlayerCount];
        private int _nextGamepadIndex;

        /// <summary>
        /// Returns the input of the given player (0 or 1), or null if none was created.
        /// </summary>
        public PlayerInput GetPlayer(int playerIndex)
        {
            return _players[playerIndex];
        }

        private void Start()
        {
            if (_playerInputPrefab == null)
            {
                Debug.LogError(
                    "PlayerInputAssigner requires a PlayerInput prefab.",
                    this);

                enabled = false;
                return;
            }

            _players[0] = CreatePlayer(0, _player1Choice);
            _players[1] = CreatePlayer(1, _player2Choice);
        }

        private PlayerInput CreatePlayer(int playerIndex, PlayerControlChoice choice)
        {
            PlayerControlChoice resolved = Resolve(playerIndex, choice);

            string scheme;
            InputDevice device;

            switch (resolved)
            {
                case PlayerControlChoice.KeyboardLeft:
                    scheme = KeyboardLeftScheme;
                    device = Keyboard.current;
                    break;

                case PlayerControlChoice.KeyboardRight:
                    scheme = KeyboardRightScheme;
                    device = Keyboard.current;
                    break;

                default:
                    scheme = GamepadScheme;
                    device = Gamepad.all[_nextGamepadIndex];
                    _nextGamepadIndex++;
                    break;
            }

            if (device == null)
            {
                Debug.LogError(
                    $"Player {playerIndex + 1}: no device found for {scheme}.",
                    this);

                return null;
            }

            PlayerInput player = PlayerInput.Instantiate(
                _playerInputPrefab.gameObject,
                playerIndex: playerIndex,
                controlScheme: scheme,
                pairWithDevice: device);

            player.transform.SetParent(transform);

            Debug.Log($"Player {playerIndex + 1}: {scheme} ({device.displayName})");
            return player;
        }

        private PlayerControlChoice Resolve(int playerIndex, PlayerControlChoice choice)
        {
            bool gamepadAvailable = Gamepad.all.Count > _nextGamepadIndex;

            if (choice == PlayerControlChoice.Auto)
            {
                if (playerIndex == 0)
                {
                    return PlayerControlChoice.KeyboardLeft;
                }

                return gamepadAvailable
                    ? PlayerControlChoice.Gamepad
                    : PlayerControlChoice.KeyboardRight;
            }

            if (choice == PlayerControlChoice.Gamepad && !gamepadAvailable)
            {
                Debug.LogWarning(
                    $"Player {playerIndex + 1}: no free gamepad, using keyboard instead.",
                    this);

                return playerIndex == 0
                    ? PlayerControlChoice.KeyboardLeft
                    : PlayerControlChoice.KeyboardRight;
            }

            return choice;
        }
    }
}
