namespace LegacySalesSystem.Web.Models;

public class EstimateHeader
{
    public string SlipNo { get; set; } = "";
    public string MitsumoriDate { get; set; } = "";
    public string TokuisakiCode { get; set; } = "";
    public string TokuisakiName { get; set; } = "";
    public int TotalAmount { get; set; }
    public string ExpiryDate { get; set; } = "";
    public string Note { get; set; } = "";
}
