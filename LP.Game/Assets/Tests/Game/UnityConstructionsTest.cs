using System.Collections.Generic;
using System.Linq;
using Assets.Scripts;
using LP.Services;
using NUnit.Framework;

namespace LP.Game.Tests.Tests.Game {
    [TestFixture]
    public class UnityConstructionsTest {

        private static readonly string[] IgnoredCoreConstructions = {
            // these constructions are only for internal use, and should not be shown in the game
            "slothsoft.resource-source"
        };
        private static readonly string[] IgnoredUnityConstructions = {
            // these constructions do not have logic, so they don't need an IConstruction
           
        };
        
        private GameContext _gameContext = new(typeof(UnityConstructionsTest).Assembly);

        [Test]
        public void TestAllCoreConstructionsPresent() {
            var missingConstructions = new List<string>();

            var coreConstructions = FindAllCoreConstructions();
            var unityConstructions = UnityConstructions.CreateGeneral(_gameContext).ToDictionary(kv => kv.Id, kv => kv);
            foreach (var coreConstruction in coreConstructions) {
                if (!unityConstructions.ContainsKey(coreConstruction.Id) && !IgnoredCoreConstructions.Contains(coreConstruction.Id)) {
                    missingConstructions.Add(coreConstruction.Id);
                }
            }
            Assert.That(0, Is.EqualTo(missingConstructions.Count), () => $"Could not find a UNITY construction for these IDs: {string.Join(", ", missingConstructions)}");
        }
        
        private IEnumerable<ConstructionDescriptor> FindAllCoreConstructions() {
            return _gameContext.Constructions.FindAll();
        }

        [Test]
        public void TestAllUnityConstructionsHaveCorrectId() {
            var missingConstructions = new List<string>();

            var coreConstructions = FindAllCoreConstructions().ToArray();
            var unityConstructions = UnityConstructions.CreateGeneral(_gameContext).Where(c => c.Descriptor is not IdOnlyConstructionDescriptor);
            foreach (var unityConstruction in unityConstructions) {
                if (coreConstructions.All(c => c.Id != unityConstruction.Id) && !IgnoredUnityConstructions.Contains(unityConstruction.Id)) {
                    missingConstructions.Add(unityConstruction.Id);
                }
            }
            
            Assert.That(0, Is.EqualTo(missingConstructions.Count), () => $"Could not find a CORE construction for these IDs: {string.Join(", ", missingConstructions)}");
        }
        
        [Test]
        public void TestAllAssetsValid() {
            var unityConstructions = UnityConstructions.CreateGeneral(_gameContext);
            foreach (var unityConstruction in unityConstructions) {
                Assert.That(unityConstruction.TumblePrefab, Is.Not.Null);
            }
        }
    }
}