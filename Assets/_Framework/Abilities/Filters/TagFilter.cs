using System.Collections.Generic;
using UnityEngine;

namespace Framework.Abilities
{
    /// <summary>
    /// Keeps only targets matching a Unity tag. Lifted from RPG-master's <c>TagFilter</c> (TagFilter.cs);
    /// the <c>CompareTag</c> yield-return body is preserved, with an added null guard.
    /// </summary>
    [CreateAssetMenu(fileName = "TagFilter", menuName = "Framework/Abilities/Filters/Tag")]
    public class TagFilter : FilterStrategy
    {
        [SerializeField] private string _tagToFilter = "";

        public override IEnumerable<GameObject> Filter(IEnumerable<GameObject> objectsToFilter)
        {
            foreach (GameObject candidate in objectsToFilter)
            {
                if (candidate != null && candidate.CompareTag(_tagToFilter))
                    yield return candidate;
            }
        }
    }
}
