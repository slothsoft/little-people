namespace LP.Game.Constructions.Tumble {
    public class PeopleSource : AbstractTumbleConstruction<LP.Constructions.PeopleSource>{

        public PeopleSource() : base(new LP.Constructions.PeopleSource(), true, false) {
        }
        
        protected override bool AllowPeopDropin() {
            return false;
        }
    }
}