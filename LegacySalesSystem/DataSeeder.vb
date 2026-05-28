Imports Microsoft.Data.Sqlite
Imports System

Public Class DataSeeder
    Public Shared Sub SeedData()
        Using conn = DbManager.GetConnection()
            Dim trans = conn.BeginTransaction()
            Try
                ' Add Customers (Already in original code, but using INSERT OR IGNORE)
                For i As Integer = 1 To 100
                    Dim cmd = conn.CreateCommand()
                    cmd.Transaction = trans
                    cmd.CommandText = "INSERT OR IGNORE INTO M_TOKUISAKI (Code, Name, ZipCode, Address, Tel) VALUES (@code, @name, @zip, @addr, @tel)"
                    cmd.Parameters.AddWithValue("@code", i.ToString("D4"))
                    cmd.Parameters.AddWithValue("@name", "得意先株式会社 " & i)
                    cmd.Parameters.AddWithValue("@zip", "100-0001")
                    cmd.Parameters.AddWithValue("@addr", "東京都千代田区1-1-" & i)
                    cmd.Parameters.AddWithValue("@tel", "03-1234-" & i.ToString("D4"))
                    cmd.ExecuteNonQuery()
                Next

                ' Add Products
                For i As Integer = 1 To 500
                    Dim cmd = conn.CreateCommand()
                    cmd.Transaction = trans
                    cmd.CommandText = "INSERT OR IGNORE INTO M_SHOHIN (Code, Name, Spec, Price, Stock) VALUES (@code, @name, @spec, @price, @stock)"
                    cmd.Parameters.AddWithValue("@code", "P" & i.ToString("D5"))
                    cmd.Parameters.AddWithValue("@name", "オフィス家具 シリーズ" & i)
                    cmd.Parameters.AddWithValue("@spec", "型番-" & i)
                    cmd.Parameters.AddWithValue("@price", (i * 100) Mod 50000 + 1000)
                    cmd.Parameters.AddWithValue("@stock", 100)
                    cmd.ExecuteNonQuery()
                Next

                Dim rnd As New Random()

                ' Add Estimate Records (Mitsumori)
                For i As Integer = 1 To 200
                    Dim slipNo As String = "M" & i.ToString("D6")
                    Dim tokuisakiCode As String = rnd.Next(1, 101).ToString("D4")
                    Dim mitsumoriDate As String = DateTime.Now.AddDays(-rnd.Next(0, 30)).ToString("yyyy-MM-dd")
                    
                    Dim totalAmount As Integer = 0
                    Dim lines As Integer = rnd.Next(1, 6)
                    
                    For j As Integer = 1 To lines
                        Dim shohinIdx As Integer = rnd.Next(1, 501)
                        Dim shohinCode As String = "P" & shohinIdx.ToString("D5")
                        Dim qty As Integer = rnd.Next(1, 11)
                        Dim unitPrice As Integer = (shohinIdx * 100) Mod 50000 + 1000
                        Dim amount As Integer = qty * unitPrice
                        totalAmount += amount
                        
                        Dim cmdLine = conn.CreateCommand()
                        cmdLine.Transaction = trans
                        cmdLine.CommandText = "INSERT OR IGNORE INTO T_MITSUMORI_MEISAI (SlipNo, LineNo, ShohinCode, Quantity, UnitPrice, Amount) VALUES (@slip, @line, @shohin, @qty, @uprice, @amt)"
                        cmdLine.Parameters.AddWithValue("@slip", slipNo)
                        cmdLine.Parameters.AddWithValue("@line", j)
                        cmdLine.Parameters.AddWithValue("@shohin", shohinCode)
                        cmdLine.Parameters.AddWithValue("@qty", qty)
                        cmdLine.Parameters.AddWithValue("@uprice", unitPrice)
                        cmdLine.Parameters.AddWithValue("@amt", amount)
                        cmdLine.ExecuteNonQuery()
                    Next

                    Dim cmdHeader = conn.CreateCommand()
                    cmdHeader.Transaction = trans
                    cmdHeader.CommandText = "INSERT OR IGNORE INTO T_MITSUMORI (SlipNo, MitsumoriDate, TokuisakiCode, TotalAmount, ExpiryDate) VALUES (@slip, @date, @tokuisaki, @total, @expiry)"
                    cmdHeader.Parameters.AddWithValue("@slip", slipNo)
                    cmdHeader.Parameters.AddWithValue("@date", mitsumoriDate)
                    cmdHeader.Parameters.AddWithValue("@tokuisaki", tokuisakiCode)
                    cmdHeader.Parameters.AddWithValue("@total", totalAmount)
                    cmdHeader.Parameters.AddWithValue("@expiry", DateTime.Parse(mitsumoriDate).AddMonths(1).ToString("yyyy-MM-dd"))
                    cmdHeader.ExecuteNonQuery()
                Next

                ' Add Sales Records (Uriage)
                For i As Integer = 1 To 500
                    Dim slipNo As String = "S" & i.ToString("D6")
                    Dim tokuisakiCode As String = rnd.Next(1, 101).ToString("D4")
                    Dim uriageDate As String = DateTime.Now.AddDays(-rnd.Next(0, 60)).ToString("yyyy-MM-dd")
                    
                    Dim totalAmount As Integer = 0
                    Dim lines As Integer = rnd.Next(1, 6)
                    
                    For j As Integer = 1 To lines
                        Dim shohinIdx As Integer = rnd.Next(1, 501)
                        Dim shohinCode As String = "P" & shohinIdx.ToString("D5")
                        Dim qty As Integer = rnd.Next(1, 11)
                        Dim unitPrice As Integer = (shohinIdx * 100) Mod 50000 + 1000
                        Dim amount As Integer = qty * unitPrice
                        totalAmount += amount
                        
                        Dim cmdLine = conn.CreateCommand()
                        cmdLine.Transaction = trans
                        cmdLine.CommandText = "INSERT OR IGNORE INTO T_URIAGE_MEISAI (SlipNo, LineNo, ShohinCode, Quantity, UnitPrice, Amount) VALUES (@slip, @line, @shohin, @qty, @uprice, @amt)"
                        cmdLine.Parameters.AddWithValue("@slip", slipNo)
                        cmdLine.Parameters.AddWithValue("@line", j)
                        cmdLine.Parameters.AddWithValue("@shohin", shohinCode)
                        cmdLine.Parameters.AddWithValue("@qty", qty)
                        cmdLine.Parameters.AddWithValue("@uprice", unitPrice)
                        cmdLine.Parameters.AddWithValue("@amt", amount)
                        cmdLine.ExecuteNonQuery()
                    Next

                    Dim cmdHeader = conn.CreateCommand()
                    cmdHeader.Transaction = trans
                    cmdHeader.CommandText = "INSERT OR IGNORE INTO T_URIAGE (SlipNo, UriageDate, TokuisakiCode, TotalAmount) VALUES (@slip, @date, @tokuisaki, @total)"
                    cmdHeader.Parameters.AddWithValue("@slip", slipNo)
                    cmdHeader.Parameters.AddWithValue("@date", uriageDate)
                    cmdHeader.Parameters.AddWithValue("@tokuisaki", tokuisakiCode)
                    cmdHeader.Parameters.AddWithValue("@total", totalAmount)
                    cmdHeader.ExecuteNonQuery()
                Next

                ' Add Invoice Records (Seikyu) - Create 50 invoices
                For i As Integer = 1 To 50
                    Dim seikyuNo As String = "K" & i.ToString("D6")
                    Dim tokuisakiCode As String = i.ToString("D4") ' Simplified: 1 invoice per customer for first 50
                    Dim seikyuDate As String = DateTime.Now.ToString("yyyy-MM-dd")
                    
                    ' Find sales slips for this customer
                    Dim cmdFind = conn.CreateCommand()
                    cmdFind.Transaction = trans
                    cmdFind.CommandText = "SELECT SlipNo, TotalAmount FROM T_URIAGE WHERE TokuisakiCode = @tokuisaki"
                    cmdFind.Parameters.AddWithValue("@tokuisaki", tokuisakiCode)
                    
                    Dim totalSeikyuAmount As Integer = 0
                    Dim slipsFound As New List(Of String)
                    Using reader = cmdFind.ExecuteReader()
                        While reader.Read()
                            slipsFound.Add(reader.GetString(0))
                            totalSeikyuAmount += reader.GetInt32(1)
                        End While
                    End Using

                    If slipsFound.Count > 0 Then
                        Dim cmdH = conn.CreateCommand()
                        cmdH.Transaction = trans
                        cmdH.CommandText = "INSERT OR IGNORE INTO T_SEIKYU (SeikyuNo, SeikyuDate, TokuisakiCode, TotalAmount, Status) VALUES (@no, @date, @tokuisaki, @total, @status)"
                        cmdH.Parameters.AddWithValue("@no", seikyuNo)
                        cmdH.Parameters.AddWithValue("@date", seikyuDate)
                        cmdH.Parameters.AddWithValue("@tokuisaki", tokuisakiCode)
                        cmdH.Parameters.AddWithValue("@total", totalSeikyuAmount)
                        cmdH.Parameters.AddWithValue("@status", If(rnd.Next(0, 2) = 0, 0, 1))
                        cmdH.ExecuteNonQuery()

                        For Each slip In slipsFound
                            Dim cmdD = conn.CreateCommand()
                            cmdD.Transaction = trans
                            cmdD.CommandText = "INSERT OR IGNORE INTO T_SEIKYU_MEISAI (SeikyuNo, SlipNo) VALUES (@no, @slip)"
                            cmdD.Parameters.AddWithValue("@no", seikyuNo)
                            cmdD.Parameters.AddWithValue("@slip", slip)
                            cmdD.ExecuteNonQuery()
                        Next
                    End If
                Next

                trans.Commit()
            Catch ex As Exception
                trans.Rollback()
                Throw
            End Try
        End Using
    End Sub
End Class
