Public Class Form2

    Private Sub BtnAdd_Click(sender As Object, e As EventArgs) Handles BtnAdd.Click
        ' ADD
        TextBox3.Text = (Val(TextBox1.Text) + Val(TextBox2.Text)).ToString()
    End Sub

    Private Sub BtnSubtract_Click(sender As Object, e As EventArgs) Handles BtnSubtract.Click
        ' SUBTRACT
        TextBox3.Text = (Val(TextBox1.Text) - Val(TextBox2.Text)).ToString()
    End Sub

    Private Sub BtnMultiply_Click(sender As Object, e As EventArgs) Handles BtnMultiply.Click
        ' MULTIPLY
        TextBox3.Text = (Val(TextBox1.Text) * Val(TextBox2.Text)).ToString()
    End Sub

    Private Sub BtnDivision_Click(sender As Object, e As EventArgs) Handles BtnDivision.Click
        ' DIVISION
        If Val(TextBox2.Text) = 0 Then
            MessageBox.Show("Cannot divide by zero")
        Else
            TextBox3.Text = (Val(TextBox1.Text) / Val(TextBox2.Text)).ToString()
        End If
    End Sub

    Private Sub BtnModulus_Click(sender As Object, e As EventArgs) Handles BtnModulus.Click
        ' MODULUS (remainder)
        If Val(TextBox2.Text) = 0 Then
            MessageBox.Show("Cannot modulus by zero")
        Else
            TextBox3.Text = (Val(TextBox1.Text) Mod Val(TextBox2.Text)).ToString()
        End If
    End Sub

    Private Sub BtnClose_Click(sender As Object, e As EventArgs) Handles BtnClose.Click
        If MessageBox.Show("Are you sure you want to quit?", "Confirm Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub
End Class
