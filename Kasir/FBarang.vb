Public Class FBarang
    Dim hrgbeli, hrgjual As Long
    Sub tampilkan(ByVal sql As String)
        cekkoneksi()
        eksekusi.Connection = conn
        eksekusi.CommandType = CommandType.Text
        eksekusi.CommandText = sql
        mda.SelectCommand = eksekusi
        ds.Tables.Clear()
        mda.Fill(ds, "data")
        dgv.DataSource = (ds.Tables("data"))
        conn.Close()
    End Sub

    Sub aturdatagrid()
        ' ==== UMUM ====
        dgv.ReadOnly = True
        dgv.AllowUserToAddRows = False
        dgv.AllowUserToResizeRows = False
        dgv.MultiSelect = False
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgv.RowHeadersVisible = False
        dgv.BorderStyle = BorderStyle.None
        dgv.BackgroundColor = Color.White

        ' ==== HEADER ====
        With dgv.ColumnHeadersDefaultCellStyle
            .BackColor = Color.FromArgb(45, 45, 48)   ' hitam soft
            .ForeColor = Color.White
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
            .Alignment = DataGridViewContentAlignment.MiddleCenter
        End With
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersHeight = 40

        ' ==== ROW ====
        With dgv.DefaultCellStyle
            .Font = New Font("Segoe UI", 10)
            .BackColor = Color.White
            .ForeColor = Color.Black
            .SelectionBackColor = Color.FromArgb(0, 120, 215) ' biru kasir
            .SelectionForeColor = Color.White
        End With

        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245)

        ' ==== GRID ====
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.GridColor = Color.LightGray

        ' ==== HEADER TEXT ====
        dgv.Columns(0).HeaderText = "Kode"
        dgv.Columns(1).HeaderText = "Nama Barang"
        dgv.Columns(2).HeaderText = "Satuan"
        dgv.Columns(3).HeaderText = "Harga Beli"
        dgv.Columns(4).HeaderText = "Harga Jual"
        dgv.Columns(5).HeaderText = "Stok"

        ' ==== WIDTH ====
        dgv.Columns(0).Width = 135
        dgv.Columns(1).Width = 243
        dgv.Columns(2).Width = 130
        dgv.Columns(3).Width = 120
        dgv.Columns(4).Width = 120
        dgv.Columns(5).Width = 80

        ' ==== ALIGNMENT ====
        dgv.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgv.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgv.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        ' ==== FORMAT ANGKA ====
        dgv.Columns(3).DefaultCellStyle.Format = "Rp #,##0"
        dgv.Columns(4).DefaultCellStyle.Format = "Rp #,##0"

        For Each col As DataGridViewColumn In dgv.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
            col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter
        Next
    End Sub

    Sub bersih()
        txtkode.Text = ""
        txtnama.Text = ""
        cmbsatuan.Text = ""
        txtbeli.Text = ""
        txtjual.Text = ""
        txtstok.Text = ""
        btnsimpan.Text = "SIMPAN"
        txtkode.Enabled = True
    End Sub

    Sub tombol()
        Dim btnedit As New DataGridViewButtonColumn
        With btnedit
            .Name = "btnedit"
            .HeaderText = ""
            .Text = "EDIT"
            .Width = 70
            .UseColumnTextForButtonValue = True
            .FlatStyle = FlatStyle.Flat
            .DefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215)
            .DefaultCellStyle.ForeColor = Color.White
            .DefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        End With
        dgv.Columns.Add(btnedit)

        Dim btnhapus As New DataGridViewButtonColumn
        With btnhapus
            .Name = "btnhapus"
            .HeaderText = ""
            .Text = "HAPUS"
            .Width = 70
            .UseColumnTextForButtonValue = True
            .FlatStyle = FlatStyle.Flat
            .DefaultCellStyle.BackColor = Color.FromArgb(192, 57, 43)
            .DefaultCellStyle.ForeColor = Color.White
            .DefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        End With
        dgv.Columns.Add(btnhapus)
    End Sub

    Sub aturButtonGrid()
        dgv.Columns("btnedit").DefaultCellStyle.Padding = New Padding(3)
        dgv.Columns("btnhapus").DefaultCellStyle.Padding = New Padding(3)
    End Sub

    Sub stylingButton()
        For Each row As DataGridViewRow In dgv.Rows
            If Not row.IsNewRow Then
                row.Cells("btnedit").Style.BackColor = Color.FromArgb(0, 120, 215)
                row.Cells("btnedit").Style.ForeColor = Color.White
                row.Cells("btnedit").Style.SelectionBackColor = Color.FromArgb(0, 120, 215)

                row.Cells("btnhapus").Style.BackColor = Color.FromArgb(192, 57, 43)
                row.Cells("btnhapus").Style.ForeColor = Color.White
                row.Cells("btnhapus").Style.SelectionBackColor = Color.FromArgb(192, 57, 43)
            End If
        Next
    End Sub


    Private Sub FBarang_Activated(ByVal sender As Object, e As System.EventArgs) Handles Me.Activated
        Call dgv.Columns.Clear()
        Call tampilkan("select * from barang")
        Call aturdatagrid()
        Call tombol()
        Call aturButtonGrid()
        Call stylingButton()
    End Sub

    Private Sub FBarang_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call dgv.Columns.Clear()
        Call tampilkan("select * from barang")
        Call aturdatagrid()
        Call tombol()
        Call aturButtonGrid()
        Call stylingButton()
    End Sub

    Private Sub EnterPindah(sender As Object, e As KeyEventArgs) _
    Handles txtkode.KeyDown, txtnama.KeyDown, cmbsatuan.KeyDown,
            txtbeli.KeyDown, txtjual.KeyDown

        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True

            Select Case sender.Name
                Case "txtkode" : txtnama.Focus()
                Case "txtnama" : cmbsatuan.Focus()
                Case "cmbsatuan" : txtbeli.Focus()
                Case "txtbeli" : txtjual.Focus()
                Case "txtjual" : txtstok.Focus()
            End Select
        End If
    End Sub

    Private Sub txtbeli_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtbeli.KeyPress
        If Strings.InStr("0123456789" & Chr(8), e.KeyChar) = 0 Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub txtbeli_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtbeli.TextChanged
        If txtbeli.Text = "" Then
            Exit Sub
        Else
            hrgbeli = txtbeli.Text
            txtbeli.Text = Format(hrgbeli, "##,##0")
            txtbeli.SelectionStart = Len(txtbeli.Text)
        End If
    End Sub

    Private Sub txtjual_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtjual.KeyPress
        If Strings.InStr("0123456789" & Chr(8), e.KeyChar) = 0 Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub txtjual_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtjual.TextChanged
        If txtjual.Text = "" Then
            Exit Sub
        Else
            hrgjual = txtjual.Text
            txtjual.Text = Format(hrgjual, "##,##0")
            txtjual.SelectionStart = Len(txtjual.Text)
        End If
    End Sub

    Private Sub txtstok_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtstok.KeyPress
        If Strings.InStr("0123456789" & Chr(8), e.KeyChar) = 0 Then
            e.KeyChar = Chr(0)
        End If
    End Sub

    Private Sub btnkeluar_Click(sender As Object, e As EventArgs) Handles btnkeluar.Click
        Me.Close()
    End Sub

    Private Sub txtkode_TextChanged(sender As Object, e As EventArgs) Handles txtkode.TextChanged
        Call cekkoneksi()
        eksekusi.Connection = conn
        eksekusi.Connection = conn
        eksekusi.CommandType = CommandType.Text
        eksekusi.CommandText = "SELECT * FROM barang where kodebrg='" & txtkode.Text & "'"
        cek = eksekusi.ExecuteReader
        cek.Read()
        If cek.HasRows Then
            txtnama.Text = cek.Item("namabrg")
            cmbsatuan.Text = cek.Item("satuanbrg")
            txtbeli.Text = cek.Item("hrgbeli")
            txtjual.Text = cek.Item("hrgjual")
            txtstok.Text = cek.Item("stokbrg")
            btnsimpan.Text = "UPDATE"
            txtkode.Enabled = False
        End If
        conn.Close()
    End Sub

    Private Sub btnbatal_Click(sender As Object, e As EventArgs) Handles btnbatal.Click
        Call bersih()
    End Sub

    Private Sub dgv_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv.CellContentClick
        Dim i As String
        Dim kode As String
        i = dgv.CurrentRow.Index
        kode = dgv.Rows.Item(i).Cells(0).Value
        If e.ColumnIndex = 6 Then
            txtkode.Text = kode
            txtnama.Focus()
        End If

        If e.ColumnIndex = 7 Then
            Dim x As Byte
            i = dgv.CurrentRow.Index
            kode = dgv.Rows(i).Cells(0).Value
            x = MsgBox("Hapus data barang dengan kode " & kode & "?", MsgBoxStyle.Critical + vbYesNo, "Konfirmasi")
            If x = vbYes Then
                Call cekkoneksi()
                eksekusi.Connection = conn
                eksekusi.CommandType = CommandType.Text
                eksekusi.CommandText = "DELETE FROM barang WHERE kodebrg='" & kode & "'"
                eksekusi.ExecuteNonQuery()
                MsgBox("Data berhasil dihapus", MsgBoxStyle.Information, "Informasi")
                dgv.Columns.Clear()
                tampilkan("SELECT * FROM barang")
                aturdatagrid()
                tombol()
                aturButtonGrid()
                stylingButton()
            End If
        End If
    End Sub

    Private Sub txtcari_TextChanged(sender As Object, e As EventArgs) Handles txtcari.TextChanged
        dgv.Columns.Clear()
        Call tampilkan("SELECT * FROM barang WHERE kodebrg like '%" & txtcari.Text & "%' or namabrg like '%" & txtcari.Text & "%'")
        aturdatagrid()
        tombol()
        aturButtonGrid()
        stylingButton()
    End Sub

    Private Sub btnsimpan_Click(ByVal sender As System.Object, e As System.EventArgs) Handles btnsimpan.Click
        If btnsimpan.Text = "SIMPAN" Then
            Call cekkoneksi()
            eksekusi.Connection = conn
            eksekusi.CommandType = CommandType.Text
            eksekusi.CommandText = "INSERT INTO barang(kodebrg,namabrg,satuanbrg,hrgbeli,hrgjual,stokbrg) VALUES('" & txtkode.Text & "', '" & txtnama.Text & "','" & cmbsatuan.Text & "','" & hrgbeli & "','" & hrgjual & "','" & txtstok.Text & "')"
            eksekusi.ExecuteNonQuery()
            MsgBox("Data Berhasil disimpan", MsgBoxStyle.Information, "Sukses")
        Else
            Call cekkoneksi()
            eksekusi.Connection = conn
            eksekusi.CommandType = CommandType.Text
            eksekusi.CommandText = "UPDATE barang SET namabrg='" & txtnama.Text & "',satuanbrg='" & cmbsatuan.Text & "',hrgbeli='" & hrgbeli & "',hrgjual='" & hrgjual & "',stokbrg='" & txtstok.Text & "' WHERE kodebrg='" & txtkode.Text & "'"
            eksekusi.ExecuteNonQuery()
            MsgBox("Data Berhasil diupdate", MsgBoxStyle.Information, "Sukses")
        End If
        Call dgv.Columns.Clear()
        Call tampilkan("select * from barang")
        Call aturdatagrid()
        Call bersih()
        Call tombol()
        Call aturButtonGrid()
        Call stylingButton()
    End Sub
End Class