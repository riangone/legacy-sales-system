using Microsoft.Data.Sqlite;

namespace LegacySalesSystem.Web.Data;

public static class DataSeeder
{
    public static void SeedData()
    {
        using var conn = DbManager.GetConnection();
        using var trans = conn.BeginTransaction();
        try
        {
            for (int i = 1; i <= 100; i++)
            {
                var cmd = conn.CreateCommand();
                cmd.Transaction = trans;
                cmd.CommandText = "INSERT OR IGNORE INTO M_TOKUISAKI (Code, Name, ZipCode, Address, Tel) VALUES (@code, @name, @zip, @addr, @tel)";
                cmd.Parameters.AddWithValue("@code", i.ToString("D4"));
                cmd.Parameters.AddWithValue("@name", "得意先株式会社 " + i);
                cmd.Parameters.AddWithValue("@zip", "100-0001");
                cmd.Parameters.AddWithValue("@addr", "東京都千代田区1-1-" + i);
                cmd.Parameters.AddWithValue("@tel", "03-1234-" + i.ToString("D4"));
                cmd.ExecuteNonQuery();
            }

            for (int i = 1; i <= 500; i++)
            {
                var cmd = conn.CreateCommand();
                cmd.Transaction = trans;
                cmd.CommandText = "INSERT OR IGNORE INTO M_SHOHIN (Code, Name, Spec, Price, Stock) VALUES (@code, @name, @spec, @price, @stock)";
                cmd.Parameters.AddWithValue("@code", "P" + i.ToString("D5"));
                cmd.Parameters.AddWithValue("@name", "オフィス家具 シリーズ" + i);
                cmd.Parameters.AddWithValue("@spec", "型番-" + i);
                cmd.Parameters.AddWithValue("@price", (i * 100) % 50000 + 1000);
                cmd.Parameters.AddWithValue("@stock", 100);
                cmd.ExecuteNonQuery();
            }

            var rnd = new Random();

            for (int i = 1; i <= 200; i++)
            {
                string slipNo = "M" + i.ToString("D6");
                string tokuisakiCode = rnd.Next(1, 101).ToString("D4");
                string mitsumoriDate = DateTime.Now.AddDays(-rnd.Next(0, 30)).ToString("yyyy-MM-dd");

                int totalAmount = 0;
                int lines = rnd.Next(1, 6);

                var details = new List<(string Code, int Qty, int Price, int Amt)>();
                for (int j = 1; j <= lines; j++)
                {
                    int shohinIdx = rnd.Next(1, 501);
                    string shohinCode = "P" + shohinIdx.ToString("D5");
                    int qty = rnd.Next(1, 11);
                    int unitPrice = (shohinIdx * 100) % 50000 + 1000;
                    int amount = qty * unitPrice;
                    totalAmount += amount;
                    details.Add((shohinCode, qty, unitPrice, amount));
                }
            }

            for (int i = 1; i <= 50; i++)
            {
                string seikyuNo = "K" + i.ToString("D6");
                string tokuisakiCode = i.ToString("D4");
                string seikyuDate = DateTime.Now.ToString("yyyy-MM-dd");

                var cmdFind = conn.CreateCommand();
                cmdFind.Transaction = trans;
                cmdFind.CommandText = "SELECT SlipNo, TotalAmount FROM T_URIAGE WHERE TokuisakiCode = @tokuisaki";
                cmdFind.Parameters.AddWithValue("@tokuisaki", tokuisakiCode);

                int totalSeikyuAmount = 0;
                var slipsFound = new List<(string SlipNo, int Amount)>();
                using (var reader = cmdFind.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        slipsFound.Add((reader.GetString(0), reader.GetInt32(1)));
                        totalSeikyuAmount += reader.GetInt32(1);
                    }
                }

                if (slipsFound.Count > 0)
                {
                    var cmdH = conn.CreateCommand();
                    cmdH.Transaction = trans;
                    cmdH.CommandText = "INSERT OR IGNORE INTO T_SEIKYU (SeikyuNo, SeikyuDate, TokuisakiCode, TotalAmount, Status) VALUES (@no, @date, @tokuisaki, @total, @status)";
                    cmdH.Parameters.AddWithValue("@no", seikyuNo);
                    cmdH.Parameters.AddWithValue("@date", seikyuDate);
                    cmdH.Parameters.AddWithValue("@tokuisaki", tokuisakiCode);
                    cmdH.Parameters.AddWithValue("@total", totalSeikyuAmount);
                    cmdH.Parameters.AddWithValue("@status", rnd.Next(0, 2));
                    cmdH.ExecuteNonQuery();

                    foreach (var slip in slipsFound)
                    {
                        var cmdD = conn.CreateCommand();
                        cmdD.Transaction = trans;
                        cmdD.CommandText = "INSERT OR IGNORE INTO T_SEIKYU_MEISAI (SeikyuNo, SlipNo) VALUES (@no, @slip)";
                        cmdD.Parameters.AddWithValue("@no", seikyuNo);
                        cmdD.Parameters.AddWithValue("@slip", slip.SlipNo);
                        cmdD.ExecuteNonQuery();
                    }
                }
            }

            trans.Commit();
        }
        catch
        {
            trans.Rollback();
            throw;
        }
    }
}
