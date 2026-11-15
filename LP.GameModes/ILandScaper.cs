using LP.GameModes.Classic;
using LP.GameModes.Creation;
using LP.GameModes.Tumble;

namespace LP.GameModes;

public interface ILandScaper<out TBoard> where TBoard : IBoard, new() {
    TBoard Create(LandScaperConfig config);
}