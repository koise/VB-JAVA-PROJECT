<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblAge = New System.Windows.Forms.Label()
        Me.txtAge = New System.Windows.Forms.TextBox()
        Me.lblGender = New System.Windows.Forms.Label()
        Me.radMale = New System.Windows.Forms.RadioButton()
        Me.radFemale = New System.Windows.Forms.RadioButton()
        Me.lblBirthday = New System.Windows.Forms.Label()
        Me.dtpBirthday = New System.Windows.Forms.DateTimePicker()
        Me.lblProgram = New System.Windows.Forms.Label()
        Me.cmbProgram = New System.Windows.Forms.ComboBox()
        Me.grpInput = New System.Windows.Forms.GroupBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.grpList = New System.Windows.Forms.GroupBox()
        Me.dgvRecords = New System.Windows.Forms.DataGridView()
        Me.grpInput.SuspendLayout()
        Me.grpList.SuspendLayout()
        CType(Me.dgvRecords, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(12, 9)
        Me.lblTitle.Size = New System.Drawing.Size(600, 30)
        Me.lblTitle.Text = "Student Registration (VB.NET)"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblName
        '
        Me.lblName.Name = "lblName"
        Me.lblName.Location = New System.Drawing.Point(15, 28)
        Me.lblName.Size = New System.Drawing.Size(100, 20)
        Me.lblName.Text = "Name:"
        '
        'txtName
        '
        Me.txtName.Name = "txtName"
        Me.txtName.Location = New System.Drawing.Point(130, 25)
        Me.txtName.Size = New System.Drawing.Size(450, 20)
        '
        'lblAge
        '
        Me.lblAge.Name = "lblAge"
        Me.lblAge.Location = New System.Drawing.Point(15, 57)
        Me.lblAge.Size = New System.Drawing.Size(100, 20)
        Me.lblAge.Text = "Age:"
        '
        'txtAge
        '
        Me.txtAge.Name = "txtAge"
        Me.txtAge.Location = New System.Drawing.Point(130, 54)
        Me.txtAge.Size = New System.Drawing.Size(80, 20)
        '
        'lblGender
        '
        Me.lblGender.Name = "lblGender"
        Me.lblGender.Location = New System.Drawing.Point(15, 86)
        Me.lblGender.Size = New System.Drawing.Size(100, 20)
        Me.lblGender.Text = "Gender:"
        '
        'radMale
        '
        Me.radMale.Name = "radMale"
        Me.radMale.Location = New System.Drawing.Point(130, 83)
        Me.radMale.Size = New System.Drawing.Size(70, 20)
        Me.radMale.Text = "Male"
        '
        'radFemale
        '
        Me.radFemale.Name = "radFemale"
        Me.radFemale.Location = New System.Drawing.Point(210, 83)
        Me.radFemale.Size = New System.Drawing.Size(80, 20)
        Me.radFemale.Text = "Female"
        '
        'lblBirthday
        '
        Me.lblBirthday.Name = "lblBirthday"
        Me.lblBirthday.Location = New System.Drawing.Point(15, 115)
        Me.lblBirthday.Size = New System.Drawing.Size(100, 20)
        Me.lblBirthday.Text = "Birthday:"
        '
        'dtpBirthday
        '
        Me.dtpBirthday.Name = "dtpBirthday"
        Me.dtpBirthday.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.dtpBirthday.Location = New System.Drawing.Point(130, 112)
        Me.dtpBirthday.Size = New System.Drawing.Size(200, 20)
        '
        'lblProgram
        '
        Me.lblProgram.Name = "lblProgram"
        Me.lblProgram.Location = New System.Drawing.Point(15, 144)
        Me.lblProgram.Size = New System.Drawing.Size(100, 20)
        Me.lblProgram.Text = "Program:"
        '
        'cmbProgram
        '
        Me.cmbProgram.Name = "cmbProgram"
        Me.cmbProgram.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbProgram.Location = New System.Drawing.Point(130, 141)
        Me.cmbProgram.Size = New System.Drawing.Size(200, 21)
        '
        'grpInput
        '
        Me.grpInput.Name = "grpInput"
        Me.grpInput.Location = New System.Drawing.Point(12, 45)
        Me.grpInput.Size = New System.Drawing.Size(600, 172)
        Me.grpInput.Text = "Enter Student Information"
        Me.grpInput.Controls.Add(Me.lblName)
        Me.grpInput.Controls.Add(Me.txtName)
        Me.grpInput.Controls.Add(Me.lblAge)
        Me.grpInput.Controls.Add(Me.txtAge)
        Me.grpInput.Controls.Add(Me.lblGender)
        Me.grpInput.Controls.Add(Me.radMale)
        Me.grpInput.Controls.Add(Me.radFemale)
        Me.grpInput.Controls.Add(Me.lblBirthday)
        Me.grpInput.Controls.Add(Me.dtpBirthday)
        Me.grpInput.Controls.Add(Me.lblProgram)
        Me.grpInput.Controls.Add(Me.cmbProgram)
        '
        'btnSave
        '
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Location = New System.Drawing.Point(180, 227)
        Me.btnSave.Size = New System.Drawing.Size(80, 28)
        Me.btnSave.Text = "Save"
        '
        'btnClear
        '
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Location = New System.Drawing.Point(270, 227)
        Me.btnClear.Size = New System.Drawing.Size(80, 28)
        Me.btnClear.Text = "Clear"
        '
        'btnRefresh
        '
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Location = New System.Drawing.Point(360, 227)
        Me.btnRefresh.Size = New System.Drawing.Size(100, 28)
        Me.btnRefresh.Text = "Refresh List"
        '
        'grpList
        '
        Me.grpList.Name = "grpList"
        Me.grpList.Location = New System.Drawing.Point(12, 264)
        Me.grpList.Size = New System.Drawing.Size(600, 200)
        Me.grpList.Text = "All Records in vb_tutorial (VB.NET + Java)"
        Me.grpList.Controls.Add(Me.dgvRecords)
        '
        'dgvRecords
        '
        Me.dgvRecords.Name = "dgvRecords"
        Me.dgvRecords.AllowUserToAddRows = False
        Me.dgvRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRecords.Location = New System.Drawing.Point(10, 20)
        Me.dgvRecords.ReadOnly = True
        Me.dgvRecords.RowHeadersVisible = False
        Me.dgvRecords.Size = New System.Drawing.Size(580, 170)
        '
        'Form1
        '
        Me.ClientSize = New System.Drawing.Size(624, 476)
        Me.Controls.Add(Me.lblTitle)
        Me.Controls.Add(Me.grpInput)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnRefresh)
        Me.Controls.Add(Me.grpList)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "VB.NET - Student Registration"
        Me.grpInput.ResumeLayout(False)
        Me.grpInput.PerformLayout()
        Me.grpList.ResumeLayout(False)
        CType(Me.dgvRecords, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents lblAge As System.Windows.Forms.Label
    Friend WithEvents txtAge As System.Windows.Forms.TextBox
    Friend WithEvents lblGender As System.Windows.Forms.Label
    Friend WithEvents radMale As System.Windows.Forms.RadioButton
    Friend WithEvents radFemale As System.Windows.Forms.RadioButton
    Friend WithEvents lblBirthday As System.Windows.Forms.Label
    Friend WithEvents dtpBirthday As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblProgram As System.Windows.Forms.Label
    Friend WithEvents cmbProgram As System.Windows.Forms.ComboBox
    Friend WithEvents grpInput As System.Windows.Forms.GroupBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents grpList As System.Windows.Forms.GroupBox
    Friend WithEvents dgvRecords As System.Windows.Forms.DataGridView
End Class
