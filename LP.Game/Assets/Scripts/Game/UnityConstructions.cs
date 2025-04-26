using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JetBrains.Annotations;
using LP;
using UnityEngine;

namespace Assets.Scripts {
    public static class UnityConstructions {

        public static IEnumerable<UnityConstruction> CreateForTumble(IGameContext gameContext) {
            return CreateGeneral(gameContext);
        }
        
        public static IEnumerable<UnityConstruction> CreateGeneral(IGameContext gameContext) {
            yield return new UnityConstruction(new IdOnlyConstructionDescriptor("slothsoft.branch"), AssetConstants.Tumble_Branch);
            yield return new UnityConstruction(new IdOnlyConstructionDescriptor("slothsoft.flummi"), AssetConstants.Tumble_Flummi);
            yield return new UnityConstruction(new IdOnlyConstructionDescriptor("slothsoft.general-slide"), AssetConstants.Tumble_Branch);
            yield return new UnityConstruction(gameContext.Constructions.Get("slothsoft.people-source"),  AssetConstants.Tumble_PeopleSource);
            yield return new UnityConstruction(gameContext.Constructions.Get("slothsoft.rocky-source"), AssetConstants.Tumble_RockySource);
            yield return new UnityConstruction(new IdOnlyConstructionDescriptor("slothsoft.trampoline"), AssetConstants.Tumble_Trampoline);
            yield return new UnityConstruction(new IdOnlyConstructionDescriptor("slothsoft.toolmaker"), AssetConstants.Tumble_ToolMaker);
            yield return new UnityConstruction(gameContext.Constructions.Get("slothsoft.warehouse"), AssetConstants.Tumble_Warehouse);
            yield return new UnityConstruction(gameContext.Constructions.Get("slothsoft.wooden-source"),  AssetConstants.Tumble_WoodenSource);
        }
    }

    public record IdOnlyConstructionDescriptor : ConstructionDescriptor {

        public IdOnlyConstructionDescriptor([NotNull] string Id) : base(
            Id,
            () => {
                Debug.LogError($"[{nameof(IdOnlyConstructionDescriptor)}] It should not be necessary to instanciate this construction: {Id}");
                return new EmptyConstruction();
            }, 
            typeof(EmptyConstruction), 
            new ConstructionConfig {
                ConsumesPeople = false,
                ProducesPeople = false,
            }) {
        }
    }
    
    public class EmptyConstruction : IConstruction {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public IStorage<IResource> Inventory { get; set; } = new Storage<IResource>();
        public IStorage<IPeop> People { get; set; } = new Storage<IPeop>();

        public Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
            return Task.CompletedTask; // nothing to do
        }

        public bool IsSameAs(IHasId<string> other) {
            return GetType() == other.GetType() && Id == other.Id;
        }
    }
}