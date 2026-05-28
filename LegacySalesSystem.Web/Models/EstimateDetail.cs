namespace LegacySalesSystem.Web.Models;

public class EstimateDetail
{
    public string SlipNo { get; set; } = "";
    public int LineNo { get; set; }
    public string ShohinCode { get; set; } = "";
    public string ShohinName { get; set; } = "";
    public int Quantity { get; set; }
    public int UnitPrice { get; set; }
    public int Amount { get; set; }
}
