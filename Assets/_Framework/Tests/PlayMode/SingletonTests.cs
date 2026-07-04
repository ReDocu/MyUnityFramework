using System.Collections;
using Framework.Core;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    // Concrete probes for the abstract singleton bases.
    public class ProbePersistentSingleton : PersistentSingleton<ProbePersistentSingleton> { }
    public class ProbeMonoSingleton : MonoSingleton<ProbeMonoSingleton> { }

    public class SingletonTests
    {
        [TearDown]
        public void TearDown()
        {
            if (ProbePersistentSingleton.HasInstance)
                UnityEngine.Object.DestroyImmediate(ProbePersistentSingleton.Instance.gameObject);
            if (ProbeMonoSingleton.HasInstance)
                UnityEngine.Object.DestroyImmediate(ProbeMonoSingleton.Instance.gameObject);
        }

        [UnityTest]
        public IEnumerator PersistentSingleton_CreatesOnDemand_AndLivesInDontDestroyOnLoad()
        {
            var instance = ProbePersistentSingleton.Instance;
            yield return null;

            Assert.IsNotNull(instance);
            Assert.IsTrue(ProbePersistentSingleton.HasInstance);
            Assert.AreEqual("DontDestroyOnLoad", instance.gameObject.scene.name);
        }

        [UnityTest]
        public IEnumerator MonoSingleton_SecondInstance_SelfDestructs()
        {
            var first = ProbeMonoSingleton.Instance; // lazily created
            yield return null;

            var duplicate = new GameObject("duplicate");
            duplicate.AddComponent<ProbeMonoSingleton>(); // Awake runs the dedup guard
            yield return null; // allow the deferred Destroy to complete

            Assert.IsTrue(duplicate == null, "Duplicate singleton GameObject should destroy itself.");
            Assert.AreSame(first, ProbeMonoSingleton.Instance);
        }
    }
}
