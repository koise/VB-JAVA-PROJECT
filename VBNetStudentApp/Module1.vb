Imports MySql.Data.MySqlClient

Module Module1

    Public conn As MySqlConnection
    Public cmd As MySqlCommand

    Public Sub openCon()
        conn = New MySqlConnection("server=localhost;username=root;password=;database=ydardelossantos_db")
        conn.Open()
    End Sub

End Module
