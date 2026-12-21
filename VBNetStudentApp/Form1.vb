Imports MySql.Data.MySqlClient

Public Class Form1

    Dim gender As String = ""

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbProgram.Items.AddRange(New String() {"BSIT", "BSCS", "BSIS"})

        Try
            openCon()
            MessageBox.Show("Connected to database!")
            conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.ToString())
        End Try

        LoadRecords()
    End Sub

    Private Sub radMale_CheckedChanged(sender As Object, e As EventArgs) Handles radMale.CheckedChanged
        gender = "Male"
    End Sub

    Private Sub radFemale_CheckedChanged(sender As Object, e As EventArgs) Handles radFemale.CheckedChanged
        gender = "Female"
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If txtName.Text = "" Or txtAge.Text = "" Or gender = "" Or cmbProgram.Text = "" Then
            MessageBox.Show("Please fill in all fields.")
            Return
        End If
        If Not IsNumeric(txtAge.Text) Then
            MessageBox.Show("Age must be a number.")
            Return
        End If

        Try
            openCon()
            cmd = New MySqlCommand()
            cmd.Connection = conn

            cmd.CommandText = "INSERT INTO student_tbl (fname, age, gender, birthday, program, saved_from) " &
                              "VALUES (@name, @age, @gender, @birthday, @program, 'VB.NET')"
            cmd.Parameters.AddWithValue("@name", txtName.Text)
            cmd.Parameters.AddWithValue("@age", txtAge.Text)
            cmd.Parameters.AddWithValue("@gender", gender)
            cmd.Parameters.AddWithValue("@birthday", dtpBirthday.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@program", cmbProgram.SelectedItem)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Successfully added!")
            ClearFields()
        Catch ex As Exception
            MessageBox.Show(ex.ToString())
        Finally
            conn.Close()
        End Try

        LoadRecords()
    End Sub

    Private Sub LoadRecords()
        Try
            openCon()
            Dim adapter As New MySqlDataAdapter(
                "SELECT id, fname, age, gender, DATE_FORMAT(birthday, '%Y-%m-%d') AS birthday, program, saved_from " &
                "FROM student_tbl ORDER BY id", conn)
            Dim table As New DataTable()
            adapter.Fill(table)
            dgvRecords.DataSource = table
        Catch ex As Exception
            MessageBox.Show(ex.ToString())
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadRecords()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearFields()
    End Sub

    Private Sub ClearFields()
        txtName.Clear()
        txtAge.Clear()
        radMale.Checked = False
        radFemale.Checked = False
        gender = ""
        dtpBirthday.Value = Date.Today
        cmbProgram.SelectedIndex = -1
        txtName.Focus()
    End Sub

End Class
