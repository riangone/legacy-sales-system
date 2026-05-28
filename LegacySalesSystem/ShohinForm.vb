Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data
Imports Microsoft.Data.Sqlite

Public Class ShohinForm
    Inherits Form

    Private dgvList As DataGridView
    Private btnClose As Button

    Public Sub New()
        Me.Text = "商品マスタ一覧"
        Me.Size = New Size(700, 500)
        Me.StartPosition = FormStartPosition.CenterParent

        dgvList = New DataGridView()
        dgvList.Dock = DockStyle.Fill
        dgvList.ReadOnly = True
        dgvList.AllowUserToAddRows = False
        dgvList.SelectionMode = DataGridViewSelectionMode.FullRowSelect

        Dim pnlBottom As New Panel()
        pnlBottom.Dock = DockStyle.Bottom
        pnlBottom.Height = 50
        
        btnClose = New Button()
        btnClose.Text = "閉じる"
        btnClose.Location = New Point(580, 10)
        AddHandler btnClose.Click, Sub() Me.Close()
        pnlBottom.Controls.Add(btnClose)

        Me.Controls.Add(dgvList)
        Me.Controls.Add(pnlBottom)

        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Using conn = DbManager.GetConnection()
                Dim cmd = conn.CreateCommand()
                cmd.CommandText = "SELECT Code as 'コード', Name as '商品名', Spec as '規格', Price as '単価', Stock as '在庫' FROM M_SHOHIN"
                Dim dt As New DataTable()
                Using reader = cmd.ExecuteReader()
                    dt.Load(reader)
                End Using
                dgvList.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("データ読み込みエラー: " & ex.Message)
        End Try
    End Sub
End Class
