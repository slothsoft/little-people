namespace LP.GodotGame.Common.Hud.Table;

public class PreviewTableModel : AbstractTableModel<int>
{
    private static readonly string[] ColumnNames = ["A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L" ];

    public PreviewTableModel()
    {
        foreach (var column in ColumnNames)
        {
            AddColumn(new ColumnConfig<int>($"Column {column}", row => $"{column} | {row}")
            {
                Width = 120f,
            });
        }
    }

    public override int RowCount => 30;
    public override int GetElement(int row) => row;
}