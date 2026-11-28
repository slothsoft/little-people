using LP.Services;

namespace LP.GodotGame.PeopVisuals;

public class PeopVisualManager : AbstractManager<string, PeopVisual>
{
	public PeopVisual FindOrDefault(string id)
	{
		var result = Find(id);
		result ??= PeopVisual.Default;
		return result;
	}
}
