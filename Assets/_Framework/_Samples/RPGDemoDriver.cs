using Framework.Abilities;
using Framework.Combat;
using Framework.Dialogue;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Framework.Samples
{
    /// <summary>
    /// Scene orchestrator for the RPG demo: ability casting (mana + cooldowns), item pickup into
    /// the inventory UI, and NPC dialogue. Verification paths (<see cref="CastAbility"/>,
    /// <see cref="TalkToNpc"/>, <see cref="TryPickupNearest"/>) are public and synchronous;
    /// <see cref="Update"/> only adds WASD movement and hotkeys over the same calls.
    /// NOTE: Inventory/Dialogue types are fully qualified — their simple names are shadowed by
    /// the sibling Framework.* namespaces inside Framework.Samples.
    /// </summary>
    public sealed class RPGDemoDriver : MonoBehaviour
    {
        [SerializeField] private AbilityUser _player;
        [SerializeField] private Health _playerHealth;
        [SerializeField] private Health _enemyHealth;
        [SerializeField] private PlayerConversant _conversant;
        [SerializeField] private AIConversant _npc;
        [SerializeField] private Framework.Inventory.Inventory _inventory;
        [SerializeField] private Ability[] _abilities;
        [SerializeField, Min(0f)] private float _moveSpeed = 5f;
        [SerializeField, Min(0f)] private float _interactRange = 3f;

        /// <summary>Number of successful casts observed via <see cref="AbilityUser.OnAbilityUsed"/>.</summary>
        public int AbilitiesUsed { get; private set; }

        /// <summary>Number of successful pickups routed through <see cref="TryPickupNearest"/>.</summary>
        public int ItemsPickedUp { get; private set; }

        public AbilityUser Player => _player;
        public Health PlayerHealth => _playerHealth;
        public Health EnemyHealth => _enemyHealth;
        public PlayerConversant Conversant => _conversant;
        public AIConversant Npc => _npc;
        public Framework.Inventory.Inventory Inventory => _inventory;
        public Ability[] Abilities => _abilities;

        private void OnEnable()
        {
            if (_player != null) _player.OnAbilityUsed += OnAbilityUsed;
        }

        private void OnDisable()
        {
            if (_player != null) _player.OnAbilityUsed -= OnAbilityUsed;
        }

        /// <summary>Cast ability [<paramref name="index"/>] through the full pipeline (keys 1..N do the same).</summary>
        public bool CastAbility(int index)
        {
            if (_player == null || _abilities == null || index < 0 || index >= _abilities.Length) return false;
            return _abilities[index] != null && _abilities[index].TryUse(_player);
        }

        /// <summary>Start the NPC conversation (key E in range does the same). Returns true when active.</summary>
        public bool TalkToNpc()
        {
            if (_conversant == null || _npc == null) return false;

            _npc.StartDialogue(_conversant);
            return _conversant.IsActive();
        }

        /// <summary>Pick up the nearest pickup within interact range into the inventory.</summary>
        public bool TryPickupNearest()
        {
            Framework.Inventory.Pickup best = null;
            float bestDistance = _interactRange;
            Vector3 origin = _player != null ? _player.transform.position : transform.position;

            foreach (Framework.Inventory.Pickup pickup in
                     FindObjectsByType<Framework.Inventory.Pickup>())
            {
                float distance = Vector3.Distance(origin, pickup.transform.position);
                if (distance <= bestDistance && pickup.CanBePickedUp())
                {
                    bestDistance = distance;
                    best = pickup;
                }
            }

            if (best == null) return false;

            best.PickupItem();
            ItemsPickedUp++;
            return true;
        }

        private void OnAbilityUsed(Ability ability) => AbilitiesUsed++;

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || _player == null) return;

            // Movement is disabled while a conversation is open (classic RPG behavior).
            bool talking = _conversant != null && _conversant.IsActive();

            if (!talking)
            {
                var input = Vector3.zero;
                if (keyboard.wKey.isPressed) input.z += 1f;
                if (keyboard.sKey.isPressed) input.z -= 1f;
                if (keyboard.aKey.isPressed) input.x -= 1f;
                if (keyboard.dKey.isPressed) input.x += 1f;

                if (input.sqrMagnitude > 0f)
                {
                    input.Normalize();
                    Transform mover = _player.transform;
                    mover.position += input * (_moveSpeed * Time.deltaTime);
                    mover.rotation = Quaternion.LookRotation(input, Vector3.up);
                }

                if (keyboard.digit1Key.wasPressedThisFrame) CastAbility(0);
                if (keyboard.digit2Key.wasPressedThisFrame) CastAbility(1);
            }

            if (keyboard.eKey.wasPressedThisFrame && !talking)
            {
                bool nearNpc = _npc != null && _player != null
                    && Vector3.Distance(_player.transform.position, _npc.transform.position) <= _interactRange;
                if (!nearNpc || !TalkToNpc()) TryPickupNearest();
            }
        }
    }
}
