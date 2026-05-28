namespace LegacySalesSystem.Web.Models;

public class Invoice
{
    public string SeikyuNo { get; set; } = "";
    public string SeikyuDate { get; set; } = "";
    public string TokuisakiCode { get; set; } = "";
    public string TokuisakiName { get; set; } = "";
    public int TotalAmount { get; set; }
    public int Status { get; set; }
    public string StatusDisplay => Status == 1 ? "入金済" : "未入金";
}
