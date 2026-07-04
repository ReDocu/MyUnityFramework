using System.Collections;
using Framework.Core;
using UnityEngine;

namespace Framework.SceneFlow
{
    /// <summary>
    /// Doorway between scenes. On contact with a tagged traveller it fades out, loads the
    /// destination scene, places the traveller at the matching portal's spawn point and
    /// fades back in. Generalized from RPG-master's <c>Portal</c>: saving is decoupled via
    /// the <see cref="PortalTransitionStarting"/>/<see cref="PortalTransitionCompleted"/>
    /// bus events, and repositioning goes through <see cref="IPortalTraveller"/> instead of
    /// hard-coded player components.
    /// </summary>
    public sealed class Portal : MonoBehaviour
    {
        [Header("Destination")]
        [SerializeField] private string _sceneName;
        [Tooltip("Portals in the destination scene sharing this id are matched as the exit.")]
        [SerializeField] private int _destinationId;
        [SerializeField] private Transform _spawnPoint;

        [Header("Trigger")]
        [SerializeField] private string _travellerTag = "Player";

        [Header("Fade timing")]
        [SerializeField] private float _fadeOutTime = 1f;
        [SerializeField] private float _fadeInTime = 1f;
        [SerializeField] private float _fadeWait = 0.25f;

        public int DestinationId => _destinationId;
        public Transform SpawnPoint => _spawnPoint;

        private bool _transitioning;

        private void OnTriggerEnter(Collider other)
        {
            if (!_transitioning && other.CompareTag(_travellerTag)) StartCoroutine(Transition());
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!_transitioning && other.CompareTag(_travellerTag)) StartCoroutine(Transition());
        }

        private IEnumerator Transition()
        {
            if (string.IsNullOrEmpty(_sceneName))
            {
                Debug.LogError("[Portal] No destination scene set.", this);
                yield break;
            }

            _transitioning = true;
            DontDestroyOnLoad(gameObject); // survive the load so this coroutine can finish

            if (Fader.HasInstance) yield return Fader.Instance.FadeOut(_fadeOutTime);

            EventBus<PortalTransitionStarting>.Raise(new PortalTransitionStarting(this));

            yield return SceneLoader.Instance.LoadScene(_sceneName, useFade: false);

            EventBus<PortalTransitionCompleted>.Raise(new PortalTransitionCompleted(this));

            Portal exit = GetMatchingPortal();
            if (exit != null) PlaceTraveller(exit);

            yield return new WaitForSeconds(_fadeWait);
            if (Fader.HasInstance) Fader.Instance.FadeIn(_fadeInTime);

            Destroy(gameObject);
        }

        private void PlaceTraveller(Portal exit)
        {
            GameObject travellerObject = GameObject.FindWithTag(_travellerTag);
            if (travellerObject == null || exit.SpawnPoint == null) return;

            Vector3 pos = exit.SpawnPoint.position;
            Quaternion rot = exit.SpawnPoint.rotation;
            if (travellerObject.TryGetComponent(out IPortalTraveller traveller)) traveller.Warp(pos, rot);
            else travellerObject.transform.SetPositionAndRotation(pos, rot);
        }

        private Portal GetMatchingPortal()
        {
            foreach (Portal portal in FindObjectsByType<Portal>())
            {
                if (portal == this) continue;
                if (portal.DestinationId == _destinationId) return portal;
            }
            return null;
        }
    }
}
