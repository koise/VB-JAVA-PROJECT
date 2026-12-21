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
        Me.grpInput = New System.Windows.Forms.GroupBox()
        Me.lblName = New System.Windows.Forms.Label()
        Me.txtName = New System.Windows.Forms.TextBox()
        Me.lblCourse = New System.Windows.Forms.Label()
        Me.cboCourse = New System.Windows.Forms.ComboBox()
        Me.lblYear = New System.Windows.Forms.Label()
        Me.cboYear = New System.Windows.Forms.ComboBox()
        Me.lblEmail = New System.Windows.Forms.Label()
        Me.txtEmail = New System.Windows.Forms.TextBox()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnRefresh = New System.Windows.Forms.Button()
        Me.grpList = New System.Windows.Forms.GroupBox()
        Me.dgvStudents = New System.Windows.Forms.DataGridView()
        Me.grpInput.SuspendLayout()
        Me.grpList.SuspendLayout()
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblTitle
        '
        Me.lblTitle.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.Location = New System.Drawing.Point(12, 9)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Size = New System.Drawing.Size(600, 30)
        Me.lblTitle.Text = "Student Registration (VB.NET)"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'grpInput
        '
        Me.grpInput.Controls.Add(Me.lblName)
        Me.grpInput.Controls.Add(Me.txtName)
        Me.grpInput.Controls.Add(Me.lblCourse)
        Me.grpInput.Controls.Add(Me.cboCourse)
        Me.grpInput.Controls.Add(Me.lblYear)
        Me.grpInput.Controls.Add(Me.cboYear)
        Me.grpInput.Controls.Add(Me.lblEmail)
        Me.grpInput.Controls.Add(Me.txtEmail)
        Me.grpInput.Location = New System.Drawing.Point(12, 45)
        Me.grpInput.Name = "grpInput"
        Me.grpInput.Size = New System.Drawing.Size(600, 140)
        Me.grpInput.Text = "Enter Student Information"
        '
        'lblName
        '
        Me.lblName.Location = New System.Drawing.Point(15, 25)
        Me.lblName.Size = New System.Drawing.Size(100, 20)
        Me.lblName.Text = "Full Name:"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(130, 22)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(450, 20)
        '
        'lblCourse
        '
        Me.lblCourse.Location = New System.Drawing.Point(15, 54)
        Me.lblCourse.Size = New System.Drawing.Size(100, 20)
        Me.lblCourse.Text = "Course:"
        '
        'cboCourse
        '
        Me.cboCourse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboCourse.Location = New System.Drawing.Point(130, 51)
        Me.cboCourse.Name = "cboCourse"
        Me.cboCourse.Size = New System.Drawing.Size(450, 21)
        '
        'lblYear
        '
        Me.lblYear.Location = New System.Drawing.Point(15, 83)
        Me.lblYear.Size = New System.Drawing.Size(100, 20)
        Me.lblYear.Text = "Year Level:"
        '
        'cboYear
        '
        Me.cboYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboYear.Location = New System.Drawing.Point(130, 80)
        Me.cboYear.Name = "cboYear"
        Me.cboYear.Size = New System.Drawing.Size(450, 21)
        '
        'lblEmail
        '
        Me.lblEmail.Location = New System.Drawing.Point(15, 112)
        Me.lblEmail.Size = New System.Drawing.Size(100, 20)
        Me.lblEmail.Text = "Email:"
        '
        'txtEmail
        '
        Me.txtEmail.Location = New System.Drawing.Point(130, 109)
        Me.txtEmail.Name = "txtEmail"
        Me.txtEmail.Size = New System.Drawing.Size(450, 20)
        '
        'btnSave
        '
        Me.btnSave.Location = New System.Drawing.Point(180, 195)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(80, 28)
        Me.btnSave.Text = "Save"
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(270, 195)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(80, 28)
        Me.btnClear.Text = "Clear"
        '
        'btnRefresh
        '
        Me.btnRefresh.Location = New System.Drawing.Point(360, 195)
        Me.btnRefresh.Name = "btnRefresh"
        Me.btnRefresh.Size = New System.Drawing.Size(100, 28)
        Me.btnRefresh.Text = "Refresh List"
        '
        'grpList
        '
        Me.grpList.Controls.Add(Me.dgvStudents)
        Me.grpList.Location = New System.Drawing.Point(12, 232)
        Me.grpList.Name = "grpList"
        Me.grpList.Size = New System.Drawing.Size(600, 200)
        Me.grpList.Text = "All Students in school_db (VB.NET + Java)"
        '
        'dgvStudents
        '
        Me.dgvStudents.AllowUserToAddRows = False
        Me.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvStudents.Location = New System.Drawing.Point(10, 20)
        Me.dgvStudents.Name = "dgvStudents"
        Me.dgvStudents.ReadOnly = True
        Me.dgvStudents.RowHeadersVisible = False
        Me.dgvStudents.Size = New System.Drawing.Size(580, 170)
        '
        'Form1
        '
        Me.ClientSize = New System.Drawing.Size(624, 444)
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
        CType(Me.dgvStudents, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents lblTitle As System.Windows.Forms.Label
    Friend WithEvents grpInput As System.Windows.Forms.GroupBox
    Friend WithEvents lblName As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents lblCourse As System.Windows.Forms.Label
    Friend WithEvents cboCourse As System.Windows.Forms.ComboBox
    Friend WithEvents lblYear As System.Windows.Forms.Label
    Friend WithEvents cboYear As System.Windows.Forms.ComboBox
    Friend WithEvents lblEmail As System.Windows.Forms.Label
    Friend WithEvents txtEmail As System.Windows.Forms.TextBox
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents btnClear As System.Windows.Forms.Button
    Friend WithEvents btnRefresh As System.Windows.Forms.Button
    Friend WithEvents grpList As System.Windows.Forms.GroupBox
    Friend WithEvents dgvStudents As System.Windows.Forms.DataGridView
End Class
