using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Framework.Input
{
    /// <summary>
    /// ScriptableObject input reader: wraps an <see cref="InputActionAsset"/>, resolves
    /// actions by name from a map, and re-broadcasts them as plain C# events/properties.
    /// No generated wrapper class required, so it works against the default Unity 6
    /// <c>InputSystem_Actions</c> asset (Player map: Move/Look/Attack/Interact/Jump/Sprint/…).
    /// <para>Being an asset, one reader can be shared by every system that needs input,
    /// decoupling gameplay from the Input System entirely.</para>
    /// </summary>
    [CreateAssetMenu(menuName = "Framework/Input/Gameplay Input Reader", fileName = "GameplayInputReader")]
    public class GameplayInputReader : ScriptableObject, IGameplayInput
    {
        [Header("Source")]
        [Tooltip("The Input Actions asset (e.g. the project's InputSystem_Actions).")]
        [SerializeField] private InputActionAsset _actions;
        [Tooltip("Action map to drive gameplay from.")]
        [SerializeField] private string _mapName = "Player";

        [Header("Action names (must match the map)")]
        [SerializeField] private string _moveAction = "Move";
        [SerializeField] private string _lookAction = "Look";
        [SerializeField] private string _jumpAction = "Jump";
        [SerializeField] private string _attackAction = "Attack";
        [SerializeField] private string _interactAction = "Interact";
        [SerializeField] private string _sprintAction = "Sprint";
        [SerializeField] private string _crouchAction = "Crouch";
        [SerializeField] private string _previousAction = "Previous";
        [SerializeField] private string _nextAction = "Next";

        private InputActionMap _map;
        private InputAction _move, _look, _jump, _attack, _interact, _sprint, _crouch, _previous, _next;
        private bool _enabled;

        public Vector2 MoveInput => _move?.ReadValue<Vector2>() ?? Vector2.zero;
        public Vector2 LookInput => _look?.ReadValue<Vector2>() ?? Vector2.zero;
        public bool IsSprinting => _sprint?.IsPressed() ?? false;
        public bool IsCrouching => _crouch?.IsPressed() ?? false;

        public event Action JumpPerformed;
        public event Action JumpCanceled;
        public event Action AttackPerformed;
        public event Action AttackCanceled;
        public event Action InteractPerformed;
        public event Action PreviousPerformed;
        public event Action NextPerformed;

        public void Enable()
        {
            if (_enabled) return;
            if (_actions == null)
            {
                Debug.LogError($"[{name}] No InputActionAsset assigned.", this);
                return;
            }

            _map = _actions.FindActionMap(_mapName, throwIfNotFound: false);
            if (_map == null)
            {
                Debug.LogError($"[{name}] Action map '{_mapName}' not found.", this);
                return;
            }

            _move = _map.FindAction(_moveAction);
            _look = _map.FindAction(_lookAction);
            _jump = _map.FindAction(_jumpAction);
            _attack = _map.FindAction(_attackAction);
            _interact = _map.FindAction(_interactAction);
            _sprint = _map.FindAction(_sprintAction);
            _crouch = _map.FindAction(_crouchAction);
            _previous = _map.FindAction(_previousAction);
            _next = _map.FindAction(_nextAction);

            if (_jump != null) { _jump.performed += OnJumpPerformed; _jump.canceled += OnJumpCanceled; }
            if (_attack != null) { _attack.performed += OnAttackPerformed; _attack.canceled += OnAttackCanceled; }
            if (_interact != null) _interact.performed += OnInteractPerformed;
            if (_previous != null) _previous.performed += OnPreviousPerformed;
            if (_next != null) _next.performed += OnNextPerformed;

            _map.Enable();
            _enabled = true;
        }

        public void Disable()
        {
            if (!_enabled) return;

            if (_jump != null) { _jump.performed -= OnJumpPerformed; _jump.canceled -= OnJumpCanceled; }
            if (_attack != null) { _attack.performed -= OnAttackPerformed; _attack.canceled -= OnAttackCanceled; }
            if (_interact != null) _interact.performed -= OnInteractPerformed;
            if (_previous != null) _previous.performed -= OnPreviousPerformed;
            if (_next != null) _next.performed -= OnNextPerformed;

            _map?.Disable();
            _enabled = false;
        }

        private void OnDisable() => Disable(); // Asset unloaded: drop callbacks to avoid leaks.

        private void OnJumpPerformed(InputAction.CallbackContext _) => JumpPerformed?.Invoke();
        private void OnJumpCanceled(InputAction.CallbackContext _) => JumpCanceled?.Invoke();
        private void OnAttackPerformed(InputAction.CallbackContext _) => AttackPerformed?.Invoke();
        private void OnAttackCanceled(InputAction.CallbackContext _) => AttackCanceled?.Invoke();
        private void OnInteractPerformed(InputAction.CallbackContext _) => InteractPerformed?.Invoke();
        private void OnPreviousPerformed(InputAction.CallbackContext _) => PreviousPerformed?.Invoke();
        private void OnNextPerformed(InputAction.CallbackContext _) => NextPerformed?.Invoke();
    }
}
