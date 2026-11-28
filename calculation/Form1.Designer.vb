<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Calculator
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Calculator))
        BtnOpen = New Button()
        lblTitle = New Label()
        PictureBox1 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' BtnOpen
        ' 
        BtnOpen.BackColor = SystemColors.ButtonFace
        BtnOpen.FlatStyle = FlatStyle.Popup
        BtnOpen.Font = New Font("SimSun-ExtG", 10F)
        BtnOpen.Location = New Point(440, 299)
        BtnOpen.Name = "BtnOpen"
        BtnOpen.Size = New Size(123, 61)
        BtnOpen.TabIndex = 0
        BtnOpen.Text = "open calculator"
        BtnOpen.UseVisualStyleBackColor = False
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.BackColor = SystemColors.Window
        lblTitle.Font = New Font("Snap ITC", 20F)
        lblTitle.ForeColor = Color.Red
        lblTitle.Location = New Point(132, 24)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(600, 44)
        lblTitle.TabIndex = 3
        lblTitle.Text = "welcome to calculation master"
        lblTitle.TextAlign = ContentAlignment.TopCenter
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(101, 71)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(319, 351)
        PictureBox1.TabIndex = 4
        PictureBox1.TabStop = False
        ' 
        ' Calculator
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Window
        ClientSize = New Size(800, 450)
        Controls.Add(PictureBox1)
        Controls.Add(lblTitle)
        Controls.Add(BtnOpen)
        ForeColor = SystemColors.ControlText
        Name = "Calculator"
        StartPosition = FormStartPosition.CenterScreen
        Text = "calculator"
        WindowState = FormWindowState.Maximized
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents BtnOpen As Button
    Friend WithEvents lblTitle As Label
    Friend WithEvents PictureBox1 As PictureBox

End Class
