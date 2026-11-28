using LP.Services;

namespace LP.GodotGame.ResourceVisuals;

public class ResourceVisualManager : AbstractManager<string, ResourceVisual>
{
	public ResourceVisual FindOrDefault(string id)
	{
		var result = Find(id);
		result ??= ResourceVisual.Default;
		return result;
	}
}
