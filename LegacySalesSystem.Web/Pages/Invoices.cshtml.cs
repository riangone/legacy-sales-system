using System.Collections.Generic;
using LegacySalesSystem.Web.Data;
using LegacySalesSystem.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;

namespace LegacySalesSystem.Web.Pages;

public class InvoicesModel : PageModel
{
    public List<Invoice> Invoices { get; set; } = [];
    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
        LoadInvoices();
    }

    public void OnPostRefresh()
    {
        LoadInvoices();
    }

    private void LoadInvoices()
    {
        try
        {
            using var conn = DbManager.GetConnection();
            var cmd = new SqliteCommand(
                "SELECT s.SeikyuNo, s.SeikyuDate, s.TokuisakiCode, t.Name, s.TotalAmount, s.Status " +
                "FROM T_SEIKYU s JOIN M_TOKUISAKI t ON s.TokuisakiCode = t.Code " +
                "ORDER BY s.SeikyuNo DESC", conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Invoices.Add(new Invoice
                {
                    SeikyuNo = reader.GetString(0),
                    SeikyuDate = reader.GetString(1),
                    TokuisakiCode = reader.GetString(2),
                    TokuisakiName = reader.GetString(3),
                    TotalAmount = reader.GetInt32(4),
                    Status = reader.GetInt32(5)
                });
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "データ読み込みエラー: " + ex.Message;
        }
    }
}
