using System.Collections.Generic;
using LegacySalesSystem.Web.Data;
using LegacySalesSystem.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;

namespace LegacySalesSystem.Web.Pages;

public class EstimatesModel : PageModel
{
    public EstimateHeader Header { get; set; } = new();
    public List<EstimateDetail> Details { get; set; } = [];
    public int TotalAmount { get; set; }
    public string? ErrorMessage { get; set; }

    public void OnGet(string? slipNo)
    {
        if (string.IsNullOrEmpty(slipNo))
        {
            Header.SlipNo = "M000001";
            return;
        }

        LoadEstimate(slipNo);
    }

    private void LoadEstimate(string slipNo)
    {
        try
        {
            using var conn = DbManager.GetConnection();

            var cmd = new SqliteCommand(
                "SELECT m.SlipNo, m.MitsumoriDate, m.TokuisakiCode, t.Name, m.TotalAmount, m.ExpiryDate, m.Note " +
                "FROM T_MITSUMORI m JOIN M_TOKUISAKI t ON m.TokuisakiCode = t.Code WHERE m.SlipNo = @slipNo", conn);
            cmd.Parameters.AddWithValue("@slipNo", slipNo);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                Header = new EstimateHeader
                {
                    SlipNo = reader.GetString(0),
                    MitsumoriDate = reader.GetString(1),
                    TokuisakiCode = reader.GetString(2),
                    TokuisakiName = reader.GetString(3),
                    TotalAmount = reader.GetInt32(4),
                    ExpiryDate = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    Note = reader.IsDBNull(6) ? "" : reader.GetString(6)
                };
                TotalAmount = Header.TotalAmount;
            }

            var cmdDetail = new SqliteCommand(
                "SELECT md.SlipNo, md.LineNo, md.ShohinCode, s.Name, md.Quantity, md.UnitPrice, md.Amount " +
                "FROM T_MITSUMORI_MEISAI md JOIN M_SHOHIN s ON md.ShohinCode = s.Code WHERE md.SlipNo = @slipNo ORDER BY md.LineNo", conn);
            cmdDetail.Parameters.AddWithValue("@slipNo", slipNo);

            using var detailReader = cmdDetail.ExecuteReader();
            while (detailReader.Read())
            {
                Details.Add(new EstimateDetail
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
