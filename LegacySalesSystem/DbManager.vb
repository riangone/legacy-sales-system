Imports Microsoft.Data.Sqlite
Imports System.IO

Public Class DbManager
    Public Shared ReadOnly DbPath As String = "SalesSystem.db"
    Public Shared ReadOnly ConnectionString As String = "Data Source=" & DbPath

    Public Shared Sub InitializeDatabase()
        If Not File.Exists(DbPath) Then
            Using conn As New SqliteConnection(ConnectionString)
                conn.Open()
                Dim cmd As SqliteCommand = conn.CreateCommand()

                ' 得意先マスタ (Customers)
                cmd.CommandText = "CREATE TABLE M_TOKUISAKI (Code TEXT PRIMARY KEY, Name TEXT NOT NULL, ZipCode TEXT, Address TEXT, Tel TEXT);"
                cmd.ExecuteNonQuery()

                ' 商品マスタ (Products)
                cmd.CommandText = "CREATE TABLE M_SHOHIN (Code TEXT PRIMARY KEY, Name TEXT NOT NULL, Spec TEXT, Price INTEGER NOT NULL, Stock INTEGER DEFAULT 0);"
                cmd.ExecuteNonQuery()

                ' 見積ヘッダ (Estimate Header)
                cmd.CommandText = "CREATE TABLE T_MITSUMORI (SlipNo TEXT PRIMARY KEY, MitsumoriDate TEXT NOT NULL, TokuisakiCode TEXT NOT NULL, TotalAmount INTEGER NOT NULL, ExpiryDate TEXT, Note TEXT, FOREIGN KEY (TokuisakiCode) REFERENCES M_TOKUISAKI(Code));"
                cmd.ExecuteNonQuery()

                ' 見積明細 (Estimate Details)
                cmd.CommandText = "CREATE TABLE T_MITSUMORI_MEISAI (SlipNo TEXT NOT NULL, LineNo INTEGER NOT NULL, ShohinCode TEXT NOT NULL, Quantity INTEGER NOT NULL, UnitPrice INTEGER NOT NULL, Amount INTEGER NOT NULL, PRIMARY KEY (SlipNo, LineNo), FOREIGN KEY (SlipNo) REFERENCES T_MITSUMORI(SlipNo), FOREIGN KEY (ShohinCode) REFERENCES M_SHOHIN(Code));"
                cmd.ExecuteNonQuery()

                ' 売上ヘッダ (Sales Header)
                cmd.CommandText = "CREATE TABLE T_URIAGE (SlipNo TEXT PRIMARY KEY, UriageDate TEXT NOT NULL, TokuisakiCode TEXT NOT NULL, TotalAmount INTEGER NOT NULL, FOREIGN KEY (TokuisakiCode) REFERENCES M_TOKUISAKI(Code));"
                cmd.ExecuteNonQuery()

                ' 売上明細 (Sales Details)
                cmd.CommandText = "CREATE TABLE T_URIAGE_MEISAI (SlipNo TEXT NOT NULL, LineNo INTEGER NOT NULL, ShohinCode TEXT NOT NULL, Quantity INTEGER NOT NULL, UnitPrice INTEGER NOT NULL, Amount INTEGER NOT NULL, PRIMARY KEY (SlipNo, LineNo), FOREIGN KEY (SlipNo) REFERENCES T_URIAGE(SlipNo), FOREIGN KEY (ShohinCode) REFERENCES M_SHOHIN(Code));"
                cmd.ExecuteNonQuery()

                ' 請求ヘッダ (Invoice Header)
                cmd.CommandText = "CREATE TABLE T_SEIKYU (SeikyuNo TEXT PRIMARY KEY, SeikyuDate TEXT NOT NULL, TokuisakiCode TEXT NOT NULL, TotalAmount INTEGER NOT NULL, Status INTEGER DEFAULT 0, FOREIGN KEY (TokuisakiCode) REFERENCES M_TOKUISAKI(Code));"
                cmd.ExecuteNonQuery()

                ' 請求明细 (Invoice Details - Link to Sales Slips)
                cmd.CommandText = "CREATE TABLE T_SEIKYU_MEISAI (SeikyuNo TEXT NOT NULL, SlipNo TEXT NOT NULL, PRIMARY KEY (SeikyuNo, SlipNo), FOREIGN KEY (SeikyuNo) REFERENCES T_SEIKYU(SeikyuNo), FOREIGN KEY (SlipNo) REFERENCES T_URIAGE(SlipNo));"
                cmd.ExecuteNonQuery()
            End Using
        End If
    End Sub

    Public Shared Function GetConnection() As SqliteConnection
        Dim conn As New SqliteConnection(ConnectionString)
        conn.Open()
        Return conn
    End Function
End Class
