using LP.GameModes.Creation;

namespace LP.GameModes;

public interface ILandScaper<out TBoard> where TBoard : IBoard, new() {
    TBoard Create(LandScaperConfig config);
}