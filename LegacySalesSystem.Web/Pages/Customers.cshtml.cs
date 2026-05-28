using System.Collections.Generic;
using LegacySalesSystem.Web.Data;
using LegacySalesSystem.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.Sqlite;

namespace LegacySalesSystem.Web.Pages;

public class CustomersModel : PageModel
{
    public List<Customer> Customers { get; set; } = [];
    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
        try
        {
            using var conn = DbManager.GetConnection();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Code, Name, ZipCode, Address, Tel FROM M_TOKUISAKI ORDER BY Code";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Customers.Add(new Customer
                {
                    Code = reader.GetString(0),
                    Name = reader.GetString(1),
                    ZipCode = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Address = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Tel = reader.IsDBNull(4) ? "" : reader.GetString(4)
                });
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "データ読み込みエラー: " + ex.Message;
        }
    }
}
