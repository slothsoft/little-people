using Godot;

public partial class WindowView : PanelContainer
{
	private Label _title = null!;

	public string Title
	{
		get;
		set
		{
			field = value;
			
			if (_title is not null)
			{
				_title.Text = value;
			}
		}
	} = "Title";
		
	public override void _Ready()
	{
		_title = GetNode<Label>("%Title");
	}
}
