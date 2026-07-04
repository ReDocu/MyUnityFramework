using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Framework.Persistence
{
    /// <summary>
    /// JSON conversion helpers for common Unity value types, so <see cref="ISaveable"/>
    /// implementations can serialize them inline without a bespoke wrapper class.
    /// Replaces RPG-master's <c>SerializableVector3</c>.
    /// </summary>
    public static class JTokenExtensions
    {
        public static JToken ToToken(this Vector3 v) => new JArray(v.x, v.y, v.z);

        public static Vector3 ToVector3(this JToken token) =>
            token is JArray { Count: 3 } a
                ? new Vector3(a[0].ToObject<float>(), a[1].ToObject<float>(), a[2].ToObject<float>())
                : Vector3.zero;

        public static JToken ToToken(this Quaternion q) => new JArray(q.x, q.y, q.z, q.w);

        public static Quaternion ToQuaternion(this JToken token) =>
            token is JArray { Count: 4 } a
                ? new Quaternion(a[0].ToObject<float>(), a[1].ToObject<float>(), a[2].ToObject<float>(), a[3].ToObject<float>())
                : Quaternion.identity;
    }
}
