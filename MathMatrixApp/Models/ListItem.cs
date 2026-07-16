namespace MathMatrixApp.Models;

public class ListItem
{
    public string IdItemList { get; set; } = string.Empty;
    public string Source1 { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Sub { get; set; }
    public string? Status { get; set; }

    public ListItem() { }

    public ListItem(string idItemList, string source1, string name)
    {
        IdItemList = idItemList;
        Source1 = source1;
        Name = name;
    }

    public override string ToString()
    {
        return $"{IdItemList},{Source1},{Name}";   // باگ قبلی رفع شد
    }
}