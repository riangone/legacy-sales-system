Imports System.Windows.Forms
Imports System.Drawing
Imports System.Data
Imports Microsoft.Data.Sqlite

Public Class MitsumoriForm
    Inherits Form

    Private txtSlipNo As TextBox
    Private dtpDate As DateTimePicker
    Private txtTokuisakiCode As TextBox
    Private lblTokuisakiName As Label
    Private dgvMeisai As DataGridView
    Private lblTotal As Label
    Private btnSave As Button
    Private btnClose As Button

    Public Sub New()
        Me.Text = "見積伝票入力"
        Me.Size = New Size(800, 600)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = Color.FromArgb(240, 240, 240)

        Dim lbl1 As New Label() With {.Text = "見積番号:", .Location = New Point(20, 20), .AutoSize = True}
        txtSlipNo = New TextBox() With {.Location = New Point(100, 18), .Width = 100, .ReadOnly = True}
        
        Dim lbl2 As New Label() With {.Text = "見積日付:", .Location = New Point(220, 20), .AutoSize = True}
        dtpDate = New DateTimePicker() With {.Location = New Point(300, 18), .Width = 120}

        Dim lbl3 As New Label() With {.Text = "得意先:", .Location = New Point(20, 50), .AutoSize = True}
        txtTokuisakiCode = New TextBox() With {.Location = New Point(100, 48), .Width = 80}
        lblTokuisakiName = New Label() With {.Text = "（得意先名を表示）", .Location = New Point(190, 50), .AutoSize = True}

        dgvMeisai = New DataGridView()
        dgvMeisai.Location = New Point(20, 90)
        dgvMeisai.Size = New Size(740, 350)
        dgvMeisai.ColumnCount = 5
        dgvMeisai.Columns(0).Name = "商品コード"
        dgvMeisai.Columns(1).Name = "商品名"
        dgvMeisai.Columns(2).Name = "単価"
        dgvMeisai.Columns(3).Name = "数量"
        dgvMeisai.Columns(4).Name = "金額"
        dgvMeisai.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        lblTotal = New Label() With {
            .Text = "合計金額: 0 円",
            .Location = New Point(550, 460),
            .Size = New Size(210, 30),
            .Font = New Font("MS UI Gothic", 14, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleRight,
            .BackColor = Color.Black,
            .ForeColor = Color.Yellow
        }

        btnSave = New Button() With {.Text = "登録 (F9)", .Location = New Point(540, 510), .Size = New Size(100, 40)}
        btnClose = New Button() With {.Text = "閉じる (ESC)", .Location = New Point(660, 510), .Size = New Size(100, 40)}

        Me.Controls.AddRange(New Control() {lbl1, txtSlipNo, lbl2, dtpDate, lbl3, txtTokuisakiCode, lblTokuisakiName, dgvMeisai, lblTotal, btnSave, btnClose})
        
        AddHandler btnClose.Click, Sub() Me.Close()
        LoadData()
    End Sub

    Private Sub LoadData()
        ' In a real app, we would load the next slip number or a specific slip
        txtSlipNo.Text = "M000001"
    End Sub
End Class
