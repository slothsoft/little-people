using System.Threading.Tasks;
using LP;
using LP.Constructions;

public class TumbleOnlyConstruction : AbstractTumbleConstruction<TumbleOnlyConstruction.EmptyConstruction> {
    
    public class EmptyConstruction : AbstractConstruction {
        public override Task UpdateSelfAsync(IUpdateContext context, long timePassedInMs) {
            return Task.CompletedTask; // noop
        }
    }

    public TumbleOnlyConstruction() : base(new EmptyConstruction(), false, false) {
    }
}