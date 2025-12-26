Public Class FLogin
    Dim userlogin, namauser, level As String
    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub cklihat_CheckedChanged(sender As Object, e As EventArgs) Handles cklihat.CheckedChanged
        If cklihat.Checked = True Then
            txtpassword.PasswordChar = ""
        Else
            txtpassword.PasswordChar = "*"
        End If
    End Sub

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        If My.Settings.remember = True Then
            ckremember.Checked = True
            txtusername.Text = My.Settings.username
            txtpassword.Text = My.Settings.password
        Else
            ckremember.Checked = False
            My.Settings.username = ""
            My.Settings.password = ""
        End If
    End Sub

    Private Sub txtusername_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles txtusername.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                txtpassword.Focus()
        End Select
    End Sub

    Private Sub txtpassword_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles txtpassword.KeyDown
        Select Case e.KeyCode
            Case Keys.Enter
                tbllogin_Click(e, AcceptButton)
        End Select
    End Sub

    Private Sub tbllogin_Click(ByVal sender As Object, ByVal e As EventArgs) Handles tbllogin.Click
        If ckremember.Checked = True Then
            My.Settings.username = txtusername.Text
            My.Settings.password = txtpassword.Text
            My.Settings.remember = True
            My.Settings.Save()
            My.Settings.Reload()
        Else
            My.Settings.remember = False
        End If
        conn.Close()
        conn.Open()
        eksekusi.Connection = conn
        eksekusi.CommandType = CommandType.Text
        eksekusi.CommandText = "select * from user where username='" & txtusername.Text & "' and userpassword=MD5('" & txtpassword.Text & "') and useraktif=1"
        cek = eksekusi.ExecuteReader
        cek.Read()
        If cek.HasRows Then
            userlogin = txtusername.Text
            namauser = cek.Item("usernama")
            level = cek.Item("userlevel")
            If level = 1 Then
                FMenu.Show()
            ElseIf level = 2 Then
                FMenu.Show()
                FMenu.MasterToolStripMenuItem.Visible = False
                FMenu.DataBarangMasukToolStripMenuItem.Visible = False
                FMenu.UserToolStripMenuItem.Visible = False
                FMenu.GantiPasswordToolStripMenuItem.Visible = False
                FMenu.LaporanToolStripMenuItem.Visible = False
            Else
                FMenu.Show()
                FMenu.MasterToolStripMenuItem.Visible = False
                FMenu.TransaksiToolStripMenuItem.Visible = False
                FMenu.UserToolStripMenuItem.Visible = False
                FMenu.GantiPasswordToolStripMenuItem.Visible = False
            End If
            FMenu.namauser.Text = namauser
        Else
            MsgBox("Username / Password Salah", MsgBoxStyle.Critical, "informasi")
            txtusername.Text = ""
            txtpassword.Text = ""
        End If
    End Sub
End Class
