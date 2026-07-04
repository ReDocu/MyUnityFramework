using System.Collections;
using Framework.Core;
using Framework.Economy;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Framework.Tests.PlayMode
{
    public class ResourceStoreProviderTests
    {
        [TearDown]
        public void TearDown() => ServiceLocator.Clear();

        [UnityTest]
        public IEnumerator ResourceStoreProvider_RegistersStore_InServiceLocator_AfterOnEnable()
        {
            var go = new GameObject("provider");
            var provider = go.AddComponent<ResourceStoreProvider>();
            yield return null; // let OnEnable register the store

            Assert.IsTrue(ServiceLocator.TryGet<ResourceStore>(out var store),
                "Provider should register its store in OnEnable.");
            Assert.AreSame(provider.Store, store);

            UnityEngine.Object.DestroyImmediate(go);
        }

        [UnityTest]
        public IEnumerator ResourceStoreProvider_Unregisters_OnDisable()
        {
            var go = new GameObject("provider");
            var provider = go.AddComponent<ResourceStoreProvider>();
            yield return null;

            Assert.IsTrue(ServiceLocator.IsRegistered<ResourceStore>());

            provider.enabled = false;
            yield return null; // OnDisable unregisters

            Assert.IsFalse(ServiceLocator.IsRegistered<ResourceStore>(),
                "Provider should unregister its store in OnDisable.");

            UnityEngine.Object.DestroyImmediate(go);
        }
    }
}
