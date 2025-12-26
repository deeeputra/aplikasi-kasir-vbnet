Imports MySql.Data.MySqlClient
Module ModuleKasir
    Dim connection As String = "server=localhost;uid=root;database=kasir"
    Public conn As New MySqlConnection(connection)
    Public eksekusi As New MySqlCommand
    Public cek As MySqlDataReader
    Public mda As New MySqlDataAdapter
    Public ds As New DataSet

    Public Sub cekkoneksi()
        Try
            conn = New MySqlConnection(connection)
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            Else
                conn.Close()
            End If
        Catch ex As Exception
            MsgBox("koneksi ke server terputus", MsgBoxStyle.Information)
            End
            Exit Sub
        End Try
    End Sub
End Module
