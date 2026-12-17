using UnityEngine;

namespace FistsOfPolygons.Presentation
{
    /// <summary>
    /// Follows the midpoint between two fighters without
    /// modifying their positions or simulation state.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class FighterCamera : MonoBehaviour
    {
        [SerializeField] private Transform _player1;
        [SerializeField] private Transform _player2;

        [SerializeField, Min(0.01f)]
        private float _smoothTimeSec = 0.2f;

        private Vector3 _offset;
        private Vector3 _velocity;

        private void Start()
        {
            if (_player1 == null || _player2 == null)
            {
                Debug.LogError(
                    "FighterCamera requires both fighter references.",
                    this);

                enabled = false;
                return;
            }

            _offset = transform.position - GetMidpoint();
        }

        private void LateUpdate()
        {
            Vector3 targetPosition = GetMidpoint() + _offset;

            transform.position = Vector3.SmoothDamp(
                transform.position,
                targetPosition,
                ref _velocity,
                _smoothTimeSec);
        }

        private Vector3 GetMidpoint()
        {
            return Vector3.Lerp(
                _player1.position,
                _player2.position,
                0.5f);
        }
    }
}
