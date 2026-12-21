' ============================================================
'  Module1 - the database connection (shared by all forms)
'
'  Needs the MySQL connector:
'    Solution Explorer > right-click References > Add Reference
'    > search "MySql.Data" > check it > OK
'  (or: Project > Manage NuGet Packages > Browse > MySql.Data > Install)
' ============================================================
Imports MySql.Data.MySqlClient

Module Module1

    ' Public = can be used in Form1 and in any other form
    Public conn As MySqlConnection
    Public cmd As MySqlCommand

    ' Call openCon() every time you need to talk to the database
    Public Sub openCon()
        ' server   = localhost (MySQL is on this computer)
        ' username = root      (XAMPP default)
        ' password =           (XAMPP default is blank)
        ' database = vb_tutorial
        conn = New MySqlConnection("server=localhost;username=root;password=;database=vb_tutorial")
        conn.Open()
    End Sub

End Module
