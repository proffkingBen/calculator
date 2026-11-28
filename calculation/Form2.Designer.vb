<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form2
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
        lblNo1 = New Label()
        TextBox1 = New TextBox()
        lblTop = New Label()
        TextBox2 = New TextBox()
        lblResult = New Label()
        TextBox3 = New TextBox()
        lblNo2 = New Label()
        BtnSubtract = New Button()
        BtnDivision = New Button()
        BtnMultiply = New Button()
        BtnAdd = New Button()
        BtnModulus = New Button()
        BtnClose = New Button()
        SuspendLayout()
        ' 
        ' lblNo1
        ' 
        lblNo1.AutoSize = True
        lblNo1.Location = New Point(199, 113)
        lblNo1.Name = "lblNo1"
        lblNo1.Size = New Size(127, 20)
        lblNo1.TabIndex = 0
        lblNo1.Text = "enter first number"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(374, 106)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(125, 27)
        TextBox1.TabIndex = 1
        ' 
        ' lblTop
        ' 
        lblTop.AutoSize = True
        lblTop.Location = New Point(333, 46)
        lblTop.Name = "lblTop"
        lblTop.Size = New Size(121, 20)
        lblTop.TabIndex = 2
        lblTop.Text = "calculate happily"
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(374, 159)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(125, 27)
        TextBox2.TabIndex = 3
        ' 
        ' lblResult
        ' 
        lblResult.AutoSize = True
        lblResult.Location = New Point(199, 212)
        lblResult.Name = "lblResult"
        lblResult.Size = New Size(49, 20)
        lblResult.TabIndex = 4
        lblResult.Text = "Result"
        ' 
        ' TextBox3
        ' 
        TextBox3.Location = New Point(374, 212)
        TextBox3.Name = "TextBox3"
        TextBox3.Size = New Size(125, 27)
        TextBox3.TabIndex = 5
        ' 
        ' lblNo2
        ' 
        lblNo2.AutoSize = True
        lblNo2.Location = New Point(199, 162)
        lblNo2.Name = "lblNo2"
        lblNo2.Size = New Size(149, 20)
        lblNo2.TabIndex = 6
        lblNo2.Text = "enter second number"
        ' 
        ' BtnSubtract
        ' 
        BtnSubtract.BackColor = Color.MediumSpringGreen
        BtnSubtract.Location = New Point(216, 288)
        BtnSubtract.Name = "BtnSubtract"
        BtnSubtract.Size = New Size(94, 29)
        BtnSubtract.TabIndex = 7
        BtnSubtract.Text = "subtract"
        BtnSubtract.UseVisualStyleBackColor = False
        ' 
        ' BtnDivision
        ' 
        BtnDivision.BackColor = Color.LightPink
        BtnDivision.ForeColor = SystemColors.Desktop
        BtnDivision.Location = New Point(460, 288)
        BtnDivision.Name = "BtnDivision"
        BtnDivision.Size = New Size(94, 29)
        BtnDivision.TabIndex = 8
        BtnDivision.Text = "division"
        BtnDivision.UseVisualStyleBackColor = False
        ' 
        ' BtnMultiply
        ' 
        BtnMultiply.BackColor = Color.Magenta
        BtnMultiply.Location = New Point(333, 288)
        BtnMultiply.Name = "BtnMultiply"
        BtnMultiply.Size = New Size(94, 29)
        BtnMultiply.TabIndex = 9
        BtnMultiply.Text = "multiply"
        BtnMultiply.UseVisualStyleBackColor = False
        ' 
        ' BtnAdd
        ' 
        BtnAdd.BackColor = Color.Cyan
        BtnAdd.Location = New Point(109, 288)
        BtnAdd.Name = "BtnAdd"
        BtnAdd.Size = New Size(94, 29)
        BtnAdd.TabIndex = 10
        BtnAdd.Text = "add"
        BtnAdd.UseVisualStyleBackColor = False
        ' 
        ' BtnModulus
        ' 
        BtnModulus.BackColor = Color.DarkViolet
        BtnModulus.ForeColor = SystemColors.Control
        BtnModulus.Location = New Point(575, 288)
        BtnModulus.Name = "BtnModulus"
        BtnModulus.Size = New Size(94, 29)
        BtnModulus.TabIndex = 11
        BtnModulus.Text = "modulus"
        BtnModulus.UseVisualStyleBackColor = False
        ' 
        ' BtnClose
        ' 
        BtnClose.BackColor = Color.Red
        BtnClose.ForeColor = Color.White
        BtnClose.Location = New Point(333, 375)
        BtnClose.Name = "BtnClose"
        BtnClose.Size = New Size(94, 29)
        BtnClose.TabIndex = 12
        BtnClose.Text = "QUIT"
        BtnClose.UseVisualStyleBackColor = False
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(BtnClose)
        Controls.Add(BtnModulus)
        Controls.Add(BtnAdd)
        Controls.Add(BtnMultiply)
        Controls.Add(BtnDivision)
        Controls.Add(BtnSubtract)
        Controls.Add(TextBox3)
        Controls.Add(lblNo2)
        Controls.Add(TextBox2)
        Controls.Add(lblResult)
        Controls.Add(lblTop)
        Controls.Add(TextBox1)
        Controls.Add(lblNo1)
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form2"
        WindowState = FormWindowState.Maximized
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblNo1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents lblTop As Label
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents lblResult As Label
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents lblNo2 As Label
    Friend WithEvents BtnSubtract As Button
    Friend WithEvents BtnDivision As Button
    Friend WithEvents BtnMultiply As Button
    Friend WithEvents BtnAdd As Button
    Friend WithEvents BtnModulus As Button
    Friend WithEvents BtnClose As Button
End Class