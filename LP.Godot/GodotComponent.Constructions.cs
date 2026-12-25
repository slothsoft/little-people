using LP.Constructions;
using LP.Constructions.Resources;
using LP.GameModes;
using LP.GodotGame.Common.Physics;
using LP.GodotGame.ConstructionVisuals;

namespace LP.GodotGame;

public partial class GodotComponent
{
	internal static ConstructionVisualManager CreateEditorConstructionVisualManager()
	{
		var result = new ConstructionVisualManager();
		RegisterConstructions(result);
		return result;
	}

	private static void RegisterConstructions(ConstructionVisualManager visualManager)
	{
		visualManager.Register(ConstructionVisual.OfType<Warehouse>(
			new PhysicsDefinition(new StadiumShapeDefinition(0.05f, 0.12f, 0.90f,0.22f))));
		visualManager.Register(ConstructionVisual.OfType<PeopleSource>(
			new PhysicsDefinition(new RectangleShapeDefinition(0.04f, 0.80f, 0.93f, 0.16f))));
		visualManager.Register(ConstructionVisual.OfType<UnknownPeopleSource>(
			new PhysicsDefinition(new RectangleShapeDefinition(0.04f, 0.80f, 0.93f, 0.16f))));
		visualManager.Register(ConstructionVisual.OfType<WoodenSource>(
			new PhysicsDefinition(new StadiumShapeDefinition(0.02f, 0.76f, 0.96f,0.2f))));
		visualManager.Register(ConstructionVisual.OfType<RockySource>(
			new PhysicsDefinition(new StadiumShapeDefinition(0.03f, 0.75f, 0.94f, 0.14f))));
	}
}
