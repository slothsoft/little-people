using Godot;

namespace LP.GodotGame.Common;

[Tool]
public partial class DayNightCycle : Node2D
{
	public const float TimeOfDayMidnight = 0f;
	public const float TimeOfDayDawn = 0.25f;
	public const float TimeOfDayNoon = 0.5f;
	public const float TimeOfDayDusk = 0.75f;
	
	private CanvasModulate _worldShadow = null!;
	private DirectionalLight2D _worldLight = null!;
	private PointLight2D _sun = null!;
	private PointLight2D _moon = null!;
	
	[Export(PropertyHint.Range, "0,1")]
	public float TimeOfDay { get; set; } = 0.5f;
	[Export]
	public LightDefinition DayLight { get; set; } = new()
	{
		LightColor = new Color("#fff0cf"),
		ShadowColor = new Color("#fff4d6"),
		Energy = 0.6f,
	};
	[Export]
	public LightDefinition NightLight { get; set; } = new()
	{
		LightColor = new Color("#b9d8ff"),
		ShadowColor = new Color("#465575"),
		Energy = 0.15f,
	};
	
	[ExportGroup("Celestial Bodies")]
	[Export]
	public Vector2 OrbitCenter { get; set; } = Vector2.Zero;
	[Export]
	public Vector2 OrbitRadius { get; set; } = new(500, 300);
	[Export]
	public float SunScale { get;
		set
		{
			field = value;
			_sun?.TextureScale = value;
		} 
	} = 4;
	[Export]
	public float MoonScale { get; 
		set
		{
			field = value;
			_moon?.TextureScale = value;
		}
	} = 2;
	
	public override void _Ready()
	{
		_worldShadow = GetNode<CanvasModulate>("%WorldShadow");
		_worldLight = GetNode<DirectionalLight2D>("%WorldLight");
		
		_sun = GetNode<PointLight2D>("%Sun");
		_sun.TextureScale = SunScale;
		
		_moon = GetNode<PointLight2D>("%Moon");
		_moon.TextureScale = MoonScale;

		UpdateLighting();
	}

	public override void _Process(double delta)
	{
		if (Engine.IsEditorHint())
		{
			var now = DateTime.Now;
			var miliseconds = (now.Second % 10) * 1000 + now.Millisecond; // 0'000 to 9'999
			var timeOfDay = miliseconds / 10000f; // 0.0 to 0.999
			TimeOfDay = timeOfDay ;
		}
		else
		{
			TimeOfDay = DateTime.Now.Second / 60.0f;
		}
		UpdateLighting();
	}

	private void UpdateLighting()
	{
		// try to create a smooth transition from one value to the other
		var daylight = Mathf.Clamp(
			Mathf.Sin((TimeOfDay - 0.25f) * Mathf.Tau),
			0f,
			1f
		);
		daylight = daylight * daylight * (3f - 2f * daylight);


		_worldShadow.Color = NightLight.ShadowColor.Lerp(DayLight.ShadowColor, daylight);
		_worldLight.Color = NightLight.LightColor.Lerp(DayLight.LightColor, daylight);
		_worldLight.Energy = Mathf.Lerp(NightLight.Energy, DayLight.Energy, daylight);
		UpdateCelestialBodies(daylight);
	}
	
	private void UpdateCelestialBodies(float daylight)
	{
		var angle = TimeOfDay * Mathf.Tau;

		// Calculate the sun position on its elliptical orbit
		_sun.Position = OrbitCenter + new Vector2(
			-Mathf.Sin(angle) * OrbitRadius.X,
			Mathf.Cos(angle) * OrbitRadius.Y
		);

		// The moon follows the same orbit, half a cycle behind
		var moonAngle = angle + Mathf.Pi;

		_moon.Position = OrbitCenter + new Vector2(
			-Mathf.Sin(moonAngle) * OrbitRadius.X,
			Mathf.Cos(moonAngle) * OrbitRadius.Y
		);

		// Fade celestial bodies during the day and night
		_sun.Energy = Mathf.Lerp(0f, DayLight.Energy,daylight);
		_moon.Energy = Mathf.Lerp(0f, NightLight.Energy,1 - daylight);
	}
}
