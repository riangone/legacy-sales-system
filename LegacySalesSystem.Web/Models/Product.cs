namespace LegacySalesSystem.Web.Models;

public class Product
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Spec { get; set; } = "";
    public int Price { get; set; }
    public int Stock { get; set; }
}
