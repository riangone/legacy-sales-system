Imports System.Windows.Forms
Imports System.Drawing

Public Class MainForm
    Inherits Form

    Private btnTokuisaki As Button
    Private btnShohin As Button
    Private btnMitsumori As Button
    Private btnUriage As Button
    Private btnSeikyu As Button
    Private btnExit As Button
    Private lblTitle As Label
    Private lblStatus As Label

    Public Sub New()
        ' 初始化数据库和数据
        DbManager.InitializeDatabase()
        DataSeeder.SeedData()

        Me.Text = "販売管理システム Ver 2.0 (見積・請求対応)"
        Me.Size = New Size(700, 500)
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.LightGray

        lblTitle = New Label()
        lblTitle.Text = "【 メインメニュー 】"
        lblTitle.Font = New Font("MS UI Gothic", 24, FontStyle.Bold)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        lblTitle.Dock = DockStyle.Top
        lblTitle.Height = 80
        Me.Controls.Add(lblTitle)

        Dim pnlButtons As New TableLayoutPanel()
        pnlButtons.RowCount = 3
        pnlButtons.ColumnCount = 2
        pnlButtons.Dock = DockStyle.Fill
        pnlButtons.Padding = New Padding(40)
        Me.Controls.Add(pnlButtons)

        btnTokuisaki = New Button()
        btnTokuisaki.Text = "得意先マスタ保守 (&M)"
        btnTokuisaki.Dock = DockStyle.Fill
        btnTokuisaki.Font = New Font("MS UI Gothic", 12)
        pnlButtons.Controls.Add(btnTokuisaki, 0, 0)

        btnShohin = New Button()
        btnShohin.Text = "商品マスタ保守 (&P)"
        btnShohin.Dock = DockStyle.Fill
        btnShohin.Font = New Font("MS UI Gothic", 12)
        pnlButtons.Controls.Add(btnShohin, 1, 0)

        btnMitsumori = New Button()
        btnMitsumori.Text = "見積データ入力 (&E)"
        btnMitsumori.Dock = DockStyle.Fill
        btnMitsumori.Font = New Font("MS UI Gothic", 12)
        pnlButtons.Controls.Add(btnMitsumori, 0, 1)

        btnUriage = New Button()
        btnUriage.Text = "売上データ入力 (&S)"
        btnUriage.Dock = DockStyle.Fill
        btnUriage.Font = New Font("MS UI Gothic", 12)
        pnlButtons.Controls.Add(btnUriage, 1, 1)

        btnSeikyu = New Button()
        btnSeikyu.Text = "請求一覧・発行 (&I)"
        btnSeikyu.Dock = DockStyle.Fill
        btnSeikyu.Font = New Font("MS UI Gothic", 12)
        pnlButtons.Controls.Add(btnSeikyu, 0, 2)

        btnExit = New Button()
        btnExit.Text = "システム終了 (ESC)"
        btnExit.Dock = DockStyle.Fill
        btnExit.Font = New Font("MS UI Gothic", 12)
        pnlButtons.Controls.Add(btnExit, 1, 2)

        lblStatus = New Label()
        lblStatus.Text = "F1:ヘルプ  F10:设定  F12:终了"
        lblStatus.Dock = DockStyle.Bottom
        lblStatus.BackColor = Color.Navy
        lblStatus.ForeColor = Color.White
        lblStatus.Font = New Font("MS UI Gothic", 10)
        Me.Controls.Add(lblStatus)

        AddHandler btnTokuisaki.Click, Sub(s, e)
                                          Using f As New TokuisakiForm()
                                              f.ShowDialog()
                                          End Using
                                      End Sub

        AddHandler btnShohin.Click, Sub(s, e)
                                        Using f As New ShohinForm()
                                            f.ShowDialog()
                                        End Using
                                    End Sub

        AddHandler btnMitsumori.Click, Sub(s, e)
                                          Using f As New MitsumoriForm()
                                              f.ShowDialog()
                                          End Using
                                      End Sub

        AddHandler btnUriage.Click, Sub(s, e)
                                        Using f As New UriageForm()
                                            f.ShowDialog()
                                        End Using
                                    End Sub

        AddHandler btnSeikyu.Click, Sub(s, e)
                                        Using f As New SeikyuForm()
                                            f.ShowDialog()
                                        End Using
                                    End Sub

        AddHandler btnExit.Click, Sub(s, e) Me.Close()
    End Sub
End Class
