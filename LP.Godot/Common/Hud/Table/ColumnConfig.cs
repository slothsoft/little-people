namespace LP.GodotGame.Common.Hud.Table;

public record ColumnConfig<TElement>(string Title, Func<TElement, object> Getter)
{
    public float Width { get; set; } = 50f;
    public ICellRenderer HeaderRenderer = new HeaderRenderer();
    public ICellRenderer CellRenderer = new CellRenderer();
}