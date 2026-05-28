Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data
Imports Microsoft.Data.Sqlite
Imports System.Collections.Generic

Public Class SeikyuForm
    Inherits Form

    Private dgvSeikyu As DataGridView
    Private btnClose As Button
    Private btnRefresh As Button

    Public Sub New()
        Me.Text = "請求一覧・発行"
        Me.Size = New Size(900, 600)
        Me.StartPosition = FormStartPosition.CenterParent
        
        Dim pnlTop As New Panel() With {.Dock = DockStyle.Top, .Height = 60}
        btnRefresh = New Button() With {.Text = "更新 (F5)", .Location = New Point(20, 15), .Size = New Size(100, 30)}
        pnlTop.Controls.Add(btnRefresh)
        
        dgvSeikyu = New DataGridView()
        dgvSeikyu.Dock = DockStyle.Fill
        dgvSeikyu.ReadOnly = True
        dgvSeikyu.AllowUserToAddRows = False
        dgvSeikyu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        Dim pnlBottom As New Panel() With {.Dock = DockStyle.Bottom, .Height = 60}
        btnClose = New Button() With {.Text = "閉じる (ESC)", .Location = New Point(770, 15), .Size = New Size(100, 30)}
        pnlBottom.Controls.Add(btnClose)

        Me.Controls.AddRange(New Control() {dgvSeikyu, pnlTop, pnlBottom})

        AddHandler btnClose.Click, Sub() Me.Close()
        AddHandler btnRefresh.Click, Sub() LoadSeikyuData()
        AddHandler Me.Load, Sub() LoadSeikyuData()
    End Sub

    Private Sub LoadSeikyuData()
        Try
            Using conn = DbManager.GetConnection()
                Dim cmd As New SqliteCommand("SELECT s.SeikyuNo, s.SeikyuDate, t.Name, s.TotalAmount, CASE s.Status WHEN 1 THEN '入金済' ELSE '未入金' END FROM T_SEIKYU s JOIN M_TOKUISAKI t ON s.TokuisakiCode = t.Code ORDER BY s.SeikyuNo DESC", conn)
                
                Dim dt As New DataTable()
                dt.Columns.Add("請求番号")
                dt.Columns.Add("請求日")
                dt.Columns.Add("得意先")
                dt.Columns.Add("合計金額", GetType(Integer))
                dt.Columns.Add("状態")

                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        dt.Rows.Add(reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetInt32(3), reader.GetString(4))
                    End While
                End Using
                
                dgvSeikyu.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("データ読み込みエラー: " & ex.Message)
        End Try
    End Sub
End Class
