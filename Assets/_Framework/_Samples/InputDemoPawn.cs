using System.Collections;
using Framework.Input;
using Framework.SceneFlow;
using TMPro;
using UnityEngine;

namespace Framework.Samples
{
    /// <summary>
    /// Pawn for the Phase 1 Input + Portal demo: driven entirely through the SO
    /// <see cref="GameplayInputReader"/> (move/sprint polled, jump/attack/interact events),
    /// and warpable across scenes as an <see cref="IPortalTraveller"/>. The optional HUD line
    /// shows the live input state so bindings are visibly exercised.
    /// </summary>
    public sealed class InputDemoPawn : MonoBehaviour, IPortalTraveller
    {
        [SerializeField] private GameplayInputReader _input;
        [SerializeField, Min(0f)] private float _moveSpeed = 5f;
        [SerializeField, Min(1f)] private float _sprintMultiplier = 1.8f;
        [SerializeField] private Renderer _flashRenderer;
        [SerializeField] private TMP_Text _statusText;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        private MaterialPropertyBlock _block;
        private Coroutine _hop;

        public GameplayInputReader Input => _input;

        /// <summary>Verification counters for the three event-driven actions.</summary>
        public int Jumps { get; private set; }
        public int Attacks { get; private set; }
        public int Interacts { get; private set; }

        private void OnEnable()
        {
            if (_input == null) return;

            _input.Enable();
            _input.JumpPerformed += OnJump;
            _input.AttackPerformed += OnAttack;
            _input.InteractPerformed += OnInteract;
        }

        private void OnDisable()
        {
            if (_input == null) return;

            _input.JumpPerformed -= OnJump;
            _input.AttackPerformed -= OnAttack;
            _input.InteractPerformed -= OnInteract;
            _input.Disable();
        }

        public void Warp(Vector3 position, Quaternion rotation)
        {
            transform.SetPositionAndRotation(position, rotation);
        }

        private void OnJump()
        {
            Jumps++;
            if (_hop == null) _hop = StartCoroutine(Hop());
        }

        private void OnAttack()
        {
            Attacks++;
            StartCoroutine(Flash());
        }

        private void OnInteract()
        {
            Interacts++;
            transform.Rotate(0f, 180f, 0f);
        }

        private IEnumerator Hop()
        {
            Vector3 start = transform.position;
            for (float t = 0f; t < 0.4f; t += Time.deltaTime)
            {
                float height = Mathf.Sin(t / 0.4f * Mathf.PI) * 1.2f;
                transform.position = new Vector3(transform.position.x, start.y + height, transform.position.z);
                yield return null;
            }
            transform.position = new Vector3(transform.position.x, start.y, transform.position.z);
            _hop = null;
        }

        private IEnumerator Flash()
        {
            if (_flashRenderer == null) yield break;

            _block ??= new MaterialPropertyBlock();
            _block.SetColor(BaseColorId, Color.white);
            _flashRenderer.SetPropertyBlock(_block);
            yield return new WaitForSeconds(0.15f);
            _flashRenderer.SetPropertyBlock(null);
        }

        private void Update()
        {
            if (_input == null) return;

            Vector2 move = _input.MoveInput;
            float speed = _moveSpeed * (_input.IsSprinting ? _sprintMultiplier : 1f);
            var planar = new Vector3(move.x, 0f, move.y);

            if (planar.sqrMagnitude > 0.0001f)
            {
                transform.position += planar * (speed * Time.deltaTime);
                transform.rotation = Quaternion.LookRotation(planar, Vector3.up);
            }

            if (_statusText != null)
            {
                _statusText.text = "Move " + move.ToString("F1")
                    + (_input.IsSprinting ? "  SPRINT" : "")
                    + "   J:" + Jumps + " A:" + Attacks + " E:" + Interacts
                    + "   (WASD move, Space jump, LMB attack, E interact — walk into the portal)";
            }
        }
    }
}
