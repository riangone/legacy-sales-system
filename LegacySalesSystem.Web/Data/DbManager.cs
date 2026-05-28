using Microsoft.Data.Sqlite;
using System.IO;

namespace LegacySalesSystem.Web.Data;

public static class DbManager
{
    public static readonly string DbPath = "SalesSystem.db";
    public static readonly string ConnectionString = "Data Source=" + DbPath;

    public static void InitializeDatabase()
    {
        if (!File.Exists(DbPath))
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();

            cmd.CommandText = "CREATE TABLE M_TOKUISAKI (Code TEXT PRIMARY KEY, Name TEXT NOT NULL, ZipCode TEXT, Address TEXT, Tel TEXT);";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "CREATE TABLE M_SHOHIN (Code TEXT PRIMARY KEY, Name TEXT NOT NULL, Spec TEXT, Price INTEGER NOT NULL, Stock INTEGER DEFAULT 0);";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "CREATE TABLE T_MITSUMORI (SlipNo TEXT PRIMARY KEY, MitsumoriDate TEXT NOT NULL, TokuisakiCode TEXT NOT NULL, TotalAmount INTEGER NOT NULL, ExpiryDate TEXT, Note TEXT, FOREIGN KEY (TokuisakiCode) REFERENCES M_TOKUISAKI(Code));";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "CREATE TABLE T_MITSUMORI_MEISAI (SlipNo TEXT NOT NULL, LineNo INTEGER NOT NULL, ShohinCode TEXT NOT NULL, Quantity INTEGER NOT NULL, UnitPrice INTEGER NOT NULL, Amount INTEGER NOT NULL, PRIMARY KEY (SlipNo, LineNo), FOREIGN KEY (SlipNo) REFERENCES T_MITSUMORI(SlipNo), FOREIGN KEY (ShohinCode) REFERENCES M_SHOHIN(Code));";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "CREATE TABLE T_URIAGE (SlipNo TEXT PRIMARY KEY, UriageDate TEXT NOT NULL, TokuisakiCode TEXT NOT NULL, TotalAmount INTEGER NOT NULL, FOREIGN KEY (TokuisakiCode) REFERENCES M_TOKUISAKI(Code));";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "CREATE TABLE T_URIAGE_MEISAI (SlipNo TEXT NOT NULL, LineNo INTEGER NOT NULL, ShohinCode TEXT NOT NULL, Quantity INTEGER NOT NULL, UnitPrice INTEGER NOT NULL, Amount INTEGER NOT NULL, PRIMARY KEY (SlipNo, LineNo), FOREIGN KEY (SlipNo) REFERENCES T_URIAGE(SlipNo), FOREIGN KEY (ShohinCode) REFERENCES M_SHOHIN(Code));";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "CREATE TABLE T_SEIKYU (SeikyuNo TEXT PRIMARY KEY, SeikyuDate TEXT NOT NULL, TokuisakiCode TEXT NOT NULL, TotalAmount INTEGER NOT NULL, Status INTEGER DEFAULT 0, FOREIGN KEY (TokuisakiCode) REFERENCES M_TOKUISAKI(Code));";
            cmd.ExecuteNonQuery();

            cmd.CommandText = "CREATE TABLE T_SEIKYU_MEISAI (SeikyuNo TEXT NOT NULL, SlipNo TEXT NOT NULL, PRIMARY KEY (SeikyuNo, SlipNo), FOREIGN KEY (SeikyuNo) REFERENCES T_SEIKYU(SeikyuNo), FOREIGN KEY (SlipNo) REFERENCES T_URIAGE(SlipNo));";
            cmd.ExecuteNonQuery();
        }
    }

    public static SqliteConnection GetConnection()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        return conn;
    }
}
