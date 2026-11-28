namespace LP.GodotGame.Common.Hud.Table;

public static class CellInfoExtensions
{
    public const string VariationHeader = "TableHeader";
    public const string VariationCellOdd = "TableCellOdd";
    public const string VariationCellEven = "TableCellEven";

    public static string GetVariation(this CellInfo cellInfo) => GetVariationFor(cellInfo.Row);
    
    public static string GetVariationFor(int row)
    {
        if (row < 0)
        {
            // this is the header
            return VariationHeader;
        }
        return row % 2 == 0 ? VariationCellOdd : VariationCellEven;
    }
}