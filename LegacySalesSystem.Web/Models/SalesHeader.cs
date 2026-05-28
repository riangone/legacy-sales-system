namespace LegacySalesSystem.Web.Models;

public class SalesHeader
{
    public string SlipNo { get; set; } = "";
    public string UriageDate { get; set; } = "";
    public string TokuisakiCode { get; set; } = "";
    public string TokuisakiName { get; set; } = "";
    public int TotalAmount { get; set; }
}
