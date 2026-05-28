using System.Collections.Generic;
using LegacySalesSystem.Web.Data;
using LegacySalesSystem.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;

namespace LegacySalesSystem.Web.Pages;

public class SalesModel : PageModel
{
    public SalesHeader Header { get; set; } = new();
    public List<SalesDetail> Details { get; set; } = [];
    public int TotalAmount { get; set; }
    public string? ErrorMessage { get; set; }

    public void OnGet(string? slipNo)
    {
        if (string.IsNullOrEmpty(slipNo))
        {
            Header.SlipNo = "S000001";
            return;
        }

        LoadSales(slipNo);
    }

    private void LoadSales(string slipNo)
    {
        try
        {
            using var conn = DbManager.GetConnection();

            var cmd = new SqliteCommand(
                "SELECT u.SlipNo, u.UriageDate, u.TokuisakiCode, t.Name, u.TotalAmount " +
                "FROM T_URIAGE u JOIN M_TOKUISAKI t ON u.TokuisakiCode = t.Code WHERE u.SlipNo = @slipNo", conn);
            cmd.Parameters.AddWithValue("@slipNo", slipNo);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                Header = new SalesHeader
                {
                    SlipNo = reader.GetString(0),
                    UriageDate = reader.GetString(1),
                    TokuisakiCode = reader.GetString(2),
                    TokuisakiName = reader.GetString(3),
                    TotalAmount = reader.GetInt32(4)
                };
                TotalAmount = Header.TotalAmount;
            }

            var cmdDetail = new SqliteCommand(
                "SELECT ud.SlipNo, ud.LineNo, ud.ShohinCode, s.Name, ud.Quantity, ud.UnitPrice, ud.Amount " +
                "FROM T_URIAGE_MEISAI ud JOIN M_SHOHIN s ON ud.ShohinCode = s.Code WHERE ud.SlipNo = @slipNo ORDER BY ud.LineNo", conn);
            cmdDetail.Parameters.AddWithValue("@slipNo", slipNo);

            using var detailReader = cmdDetail.ExecuteReader();
            while (detailReader.Read())
            {
                Details.Add(new SalesDetail
                {
                    SlipNo = detailReader.GetString(0),
                    LineNo = detailReader.GetInt32(1),
                    ShohinCode = detailReader.GetString(2),
                    ShohinName = detailReader.GetString(3),
                    Quantity = detailReader.GetInt32(4),
                    UnitPrice = detailReader.GetInt32(5),
                    Amount = detailReader.GetInt32(6)
                });
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "データ読み込みエラー: " + ex.Message;
        }
    }
}
