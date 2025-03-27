using LP.Constructions;

namespace LP.Game.Constructions.Tumble {
    public class PeopleSourceScript : TumbleConstructionScript<PeopleSource>{

        public PeopleSourceScript() : base(new PeopleSource(), true, false) {
        }
        
        protected override bool AllowPeopDropin() {
            return false;
        }
    }
}