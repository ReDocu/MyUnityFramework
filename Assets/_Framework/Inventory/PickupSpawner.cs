using Framework.Persistence;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Framework.Inventory
{
    /// <summary>
    /// Editor-placed spawner that instantiates a pickup child on <c>Awake</c> and persists only a
    /// collected flag. From RPG-master's GameDev.tv <c>PickupSpawner</c>, modernized to
    /// <see cref="Framework.Persistence.ISaveable"/> JToken (<c>new JValue(IsCollected())</c>). This
    /// is the correct save path for scene-authored world items: the spawner lives on an
    /// editor-authored GameObject that owns a <c>SaveableEntity</c> GUID, unlike runtime-dropped
    /// pickups which have none.
    /// </summary>
    public class PickupSpawner : MonoBehaviour, ISaveable
    {
        [Tooltip("The item to spawn as a pickup.")]
        [SerializeField] private InventoryItem _item;

        [Tooltip("How many items the spawned pickup carries (stackable items only).")]
        [SerializeField, Min(1)] private int _number = 1;

        private void Awake()
        {
            // Spawn in Awake so the save system can destroy it afterwards if already collected.
            SpawnPickup();
        }

        /// <summary>The spawned pickup, or <c>null</c> once it has been collected.</summary>
        public Pickup GetPickup() => GetComponentInChildren<Pickup>();

        /// <summary>True once the spawned pickup has been collected (removed).</summary>
        public bool IsCollected() => GetPickup() == null;

        /// <summary>Capture whether the pickup has been collected.</summary>
        public JToken CaptureState() => new JValue(IsCollected());

        /// <summary>Spawn or destroy the child pickup so the world matches the saved collected state.</summary>
        public void RestoreState(JToken state)
        {
            bool shouldBeCollected = state.ToObject<bool>();

            if (shouldBeCollected && !IsCollected()) DestroyPickup();
            if (!shouldBeCollected && IsCollected()) SpawnPickup();
        }

        private void SpawnPickup()
        {
            Pickup spawned = _item.SpawnPickup(transform.position, _number);
            spawned.transform.SetParent(transform);
        }

        private void DestroyPickup()
        {
            if (GetPickup() != null) Destroy(GetPickup().gameObject);
        }
    }
}
