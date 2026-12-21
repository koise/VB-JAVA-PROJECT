' ============================================================
'  VB.NET app - Student Registration
'
'  Saves students into the SAME MySQL database (school_db) that
'  the Java Swing app uses. Every record saved here is marked "VB.NET".
'
'  Needs the NuGet package:  MySql.Data
'  (Project > Manage NuGet Packages > Browse > "MySql.Data" > Install)
' ============================================================
Imports MySql.Data.MySqlClient

Public Class Form1

    ' ---------- 1. Database settings (same as the Java app) ----------
    Dim connString As String = "server=localhost;port=3306;database=school_db;" &
                               "user=student_user;password=student123;"

    ' ---------- 2. When the form opens ----------
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboCourse.Items.AddRange(New String() {"BSIT", "BSCS", "BSIS", "BSEMC"})
        cboYear.Items.AddRange(New String() {"1", "2", "3", "4"})
        cboCourse.SelectedIndex = 0
        cboYear.SelectedIndex = 0
        LoadStudents()
    End Sub

    ' ---------- 3. SAVE button: insert the input into the database ----------
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' Simple check: name is required
        If txtName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the full name.")
            Return
        End If

        Dim sql As String = "INSERT INTO students (full_name, course, year_level, email, source_app) " &
                            "VALUES (@name, @course, @year, @email, @source)"

        Try
            ' "Using" closes the connection for us automatically
            Using con As New MySqlConnection(connString)
                con.Open()
                Using cmd As New MySqlCommand(sql, con)
                    cmd.Parameters.AddWithValue("@name", txtName.Text.Trim())
                    cmd.Parameters.AddWithValue("@course", cboCourse.Text)
                    cmd.Parameters.AddWithValue("@year", CInt(cboYear.Text))
                    cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                    cmd.Parameters.AddWithValue("@source", "VB.NET")   ' mark that this came from the VB app
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Student saved to database!")
            ClearForm()
            LoadStudents()

        Catch ex As Exception
            MessageBox.Show("Database error: " & ex.Message)
        End Try
    End Sub

    ' ---------- 4. Show all students in the grid ----------
    Private Sub LoadStudents()
        Try
            Using con As New MySqlConnection(connString)
                Dim sql As String = "SELECT id AS 'ID', full_name AS 'Full Name', course AS 'Course', " &
                                    "year_level AS 'Year', email AS 'Email', source_app AS 'Saved From' " &
                                    "FROM students ORDER BY id"
                Dim adapter As New MySqlDataAdapter(sql, con)
                Dim table As New DataTable()
                adapter.Fill(table)
                dgvStudents.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Cannot load students: " & ex.Message)
        End Try
    End Sub

    ' ---------- 5. CLEAR button ----------
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    Private Sub ClearForm()
        txtName.Clear()
        txtEmail.Clear()
        cboCourse.SelectedIndex = 0
        cboYear.SelectedIndex = 0
        txtName.Focus()
    End Sub

    ' ---------- 6. REFRESH button ----------
    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadStudents()
    End Sub

End Class
