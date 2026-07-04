using UnityEngine;

namespace Framework.ProcGen
{
    /// <summary>
    /// Marks a [Flags] enum field so the inspector shows a multi-select mask instead of the
    /// default single-choice popup (drawer lives in Framework.ProcGen.Editor). Lifted from
    /// unity-procedural-level-generation's <c>EnumFlagsAttribute</c>; the unused name payload
    /// was dropped and the hand-rolled toggle grid replaced with <c>EnumFlagsField</c>.
    /// </summary>
    public class EnumFlagsAttribute : PropertyAttribute
    {
    }
}
