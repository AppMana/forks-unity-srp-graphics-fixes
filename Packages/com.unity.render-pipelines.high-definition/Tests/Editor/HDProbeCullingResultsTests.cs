using System.Collections.Generic;
using NUnit.Framework;

namespace UnityEngine.Rendering.HighDefinition.Tests
{
    class HDProbeCullingResultsTests
    {
        readonly List<GameObject> m_GameObjects = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (var gameObject in m_GameObjects)
                Object.DestroyImmediate(gameObject);
        }

        [Test]
        public void OverrideCullResultsIncludesAllActiveProbeTypes()
        {
            var reflectionProbe = CreateReflectionProbe("Active Reflection Probe");
            var customReflectionProbe = CreateReflectionProbe("Active Custom Reflection Probe");
            customReflectionProbe.mode = ProbeSettings.Mode.Custom;
            var planarProbe = CreateProbe<PlanarReflectionProbe>("Active Planar Probe");
            var inactiveProbe = CreateReflectionProbe("Inactive Reflection Probe");
            inactiveProbe.gameObject.SetActive(false);

            var results = new HDProbeCullingResults();
            results.AddProbe(inactiveProbe);

            HDProbeSystem.OverrideCullResultsWithAllActiveProbes(ref results);

            Assert.That(results.visibleProbes, Does.Contain(reflectionProbe));
            Assert.That(results.visibleProbes, Does.Contain(customReflectionProbe));
            Assert.That(results.visibleProbes, Does.Contain(planarProbe));
            CollectionAssert.DoesNotContain(results.visibleProbes, inactiveProbe);
        }

        HDAdditionalReflectionData CreateReflectionProbe(string name)
        {
            var gameObject = CreateGameObject(name);
            gameObject.AddComponent<ReflectionProbe>();
            return gameObject.AddComponent<HDAdditionalReflectionData>();
        }

        T CreateProbe<T>(string name) where T : HDProbe
            => CreateGameObject(name).AddComponent<T>();

        GameObject CreateGameObject(string name)
        {
            var gameObject = new GameObject(name);
            m_GameObjects.Add(gameObject);
            return gameObject;
        }
    }
}
