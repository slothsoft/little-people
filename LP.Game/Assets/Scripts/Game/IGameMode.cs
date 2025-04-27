namespace Assets.Scripts {
    public interface IGameMode {
        public static readonly IGameMode Tumble = new TumbleMode();

        private class TumbleMode : IGameMode {

        }
    }
}