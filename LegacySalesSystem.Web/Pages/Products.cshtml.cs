using System.Collections.Generic;
using LegacySalesSystem.Web.Data;
using LegacySalesSystem.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LegacySalesSystem.Web.Pages;

public class ProductsModel : PageModel
{
    public List<Product> Products { get; set; } = [];
    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
        try
        {
            using var conn = DbManager.GetConnection();
            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Code, Name, Spec, Price, Stock FROM M_SHOHIN ORDER BY Code";
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                Products.Add(new Product
                {
                    Code = reader.GetString(0),
                    Name = reader.GetString(1),
                    Spec = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Price = reader.GetInt32(3),
                    Stock = reader.GetInt32(4)
                });
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = "データ読み込みエラー: " + ex.Message;
        }
    }
}
