

Public Class Form1
    Dim operation As String
    Dim firstValue As Double
    Dim secondValue As Double
    Dim result As Double

    Private Sub btn_Click(sender As Object, e As EventArgs) Handles Button1.Click, Button2.Click, Button3.Click,
        Button4.Click, Button5.Click, Button6.Click, Button7.Click, Button8.Click, Button9.Click, Button0.Click, ButtonDot.Click
        TextBox1.Text = TextBox1.Text + DirectCast(sender, Button).Text
    End Sub

    Private Sub Operator_Click(sender As Object, e As EventArgs) Handles ButtonAdd.Click, ButtonSub.Click, ButtonMul.Click, ButtonDiv.Click
        firstValue = Val(TextBox1.Text)
        operation = DirectCast(sender, Button).Text
        TextBox1.Text = TextBox1.Text & " " & operation & " "
    End Sub

    Private Sub ButtonEqual_Click(sender As Object, e As EventArgs) Handles ButtonEqual.Click

        Dim parts() As String = TextBox1.Text.Split(New Char() {" "c})
        Try
            If parts.Length >= 3 Then
                firstValue = Val(parts(0))
                operation = parts(1)
                secondValue = Val(parts(2))
            End If
        Catch
        End Try

        Select Case operation
            Case "+"
                result = firstValue + secondValue
            Case "-"
                result = firstValue - secondValue
            Case "*"
                result = firstValue * secondValue
            Case "/"
                If secondValue <> 0 Then
                    result = firstValue / secondValue
                Else
                    MessageBox.Show("Division sur zéro est impossible!")
                    Exit Sub
                End If
        End Select

        TextBox1.Text = TextBox1.Text & " = " & result.ToString()
    End Sub

    Private Sub ButtonClear_Click(sender As Object, e As EventArgs) Handles ButtonClear.Click
        TextBox1.Clear()
        firstValue = 0
        secondValue = 0
        result = 0
    End Sub
End Class




