Public Class FMenu

    Private Sub DataBarangToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DataBarangToolStripMenuItem.Click
        FBarang.MdiParent = Me
        FBarang.WindowState = FormWindowState.Maximized
        FBarang.Show()
    End Sub
End Class