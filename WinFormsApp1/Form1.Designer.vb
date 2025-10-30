<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        TextBox1 = New TextBox()
        Button1 = New Button()
        Button2 = New Button()
        Button3 = New Button()
        ButtonAdd = New Button()
        Button4 = New Button()
        Button5 = New Button()
        Button6 = New Button()
        ButtonSub = New Button()
        Button7 = New Button()
        Button8 = New Button()
        Button9 = New Button()
        ButtonMul = New Button()
        Button0 = New Button()
        ButtonDot = New Button()
        ButtonClear = New Button()
        ButtonDiv = New Button()
        ButtonEqual = New Button()
        SuspendLayout()
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(25, 33)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(383, 31)
        TextBox1.TabIndex = 0
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(25, 102)
        Button1.Name = "Button1"
        Button1.Size = New Size(69, 58)
        Button1.TabIndex = 1
        Button1.Text = "1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(121, 102)
        Button2.Name = "Button2"
        Button2.Size = New Size(70, 58)
        Button2.TabIndex = 2
        Button2.Text = "2"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(219, 102)
        Button3.Name = "Button3"
        Button3.Size = New Size(69, 58)
        Button3.TabIndex = 3
        Button3.Text = "3"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' ButtonAdd
        ' 
        ButtonAdd.Location = New Point(322, 102)
        ButtonAdd.Name = "ButtonAdd"
        ButtonAdd.Size = New Size(86, 58)
        ButtonAdd.TabIndex = 4
        ButtonAdd.Text = "+"
        ButtonAdd.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(25, 187)
        Button4.Name = "Button4"
        Button4.Size = New Size(69, 56)
        Button4.TabIndex = 5
        Button4.Text = "4"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.Location = New Point(121, 187)
        Button5.Name = "Button5"
        Button5.Size = New Size(70, 56)
        Button5.TabIndex = 6
        Button5.Text = "5"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Button6
        ' 
        Button6.Location = New Point(219, 187)
        Button6.Name = "Button6"
        Button6.Size = New Size(69, 56)
        Button6.TabIndex = 7
        Button6.Text = "6"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' ButtonSub
        ' 
        ButtonSub.Location = New Point(322, 187)
        ButtonSub.Name = "ButtonSub"
        ButtonSub.Size = New Size(86, 56)
        ButtonSub.TabIndex = 8
        ButtonSub.Text = "-"
        ButtonSub.UseVisualStyleBackColor = True
        ' 
        ' Button7
        ' 
        Button7.Location = New Point(25, 272)
        Button7.Name = "Button7"
        Button7.Size = New Size(69, 57)
        Button7.TabIndex = 9
        Button7.Text = "7"
        Button7.UseVisualStyleBackColor = True
        ' 
        ' Button8
        ' 
        Button8.Location = New Point(121, 272)
        Button8.Name = "Button8"
        Button8.Size = New Size(70, 57)
        Button8.TabIndex = 10
        Button8.Text = "8"
        Button8.UseVisualStyleBackColor = True
        ' 
        ' Button9
        ' 
        Button9.Location = New Point(219, 272)
        Button9.Name = "Button9"
        Button9.Size = New Size(69, 57)
        Button9.TabIndex = 11
        Button9.Text = "9"
        Button9.UseVisualStyleBackColor = True
        ' 
        ' ButtonMul
        ' 
        ButtonMul.Location = New Point(322, 272)
        ButtonMul.Name = "ButtonMul"
        ButtonMul.Size = New Size(86, 57)
        ButtonMul.TabIndex = 12
        ButtonMul.Text = "*"
        ButtonMul.UseVisualStyleBackColor = True
        ' 
        ' Button0
        ' 
        Button0.Location = New Point(25, 364)
        Button0.Name = "Button0"
        Button0.Size = New Size(69, 62)
        Button0.TabIndex = 13
        Button0.Text = "0"
        Button0.UseVisualStyleBackColor = True
        ' 
        ' ButtonDot
        ' 
        ButtonDot.Location = New Point(121, 364)
        ButtonDot.Name = "ButtonDot"
        ButtonDot.Size = New Size(70, 62)
        ButtonDot.TabIndex = 14
        ButtonDot.Text = "."
        ButtonDot.UseVisualStyleBackColor = True
        ' 
        ' ButtonClear
        ' 
        ButtonClear.BackColor = Color.Red
        ButtonClear.Location = New Point(219, 364)
        ButtonClear.Name = "ButtonClear"
        ButtonClear.Size = New Size(69, 62)
        ButtonClear.TabIndex = 15
        ButtonClear.Text = "C"
        ButtonClear.UseVisualStyleBackColor = False
        ' 
        ' ButtonDiv
        ' 
        ButtonDiv.Location = New Point(322, 364)
        ButtonDiv.Name = "ButtonDiv"
        ButtonDiv.Size = New Size(86, 62)
        ButtonDiv.TabIndex = 16
        ButtonDiv.Text = "/"
        ButtonDiv.UseVisualStyleBackColor = True
        ' 
        ' ButtonEqual
        ' 
        ButtonEqual.BackColor = Color.Lime
        ButtonEqual.Location = New Point(25, 458)
        ButtonEqual.Name = "ButtonEqual"
        ButtonEqual.Size = New Size(383, 58)
        ButtonEqual.TabIndex = 17
        ButtonEqual.Text = "="
        ButtonEqual.UseVisualStyleBackColor = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(446, 640)
        Controls.Add(ButtonEqual)
        Controls.Add(ButtonDiv)
        Controls.Add(ButtonClear)
        Controls.Add(ButtonDot)
        Controls.Add(Button0)
        Controls.Add(ButtonMul)
        Controls.Add(Button9)
        Controls.Add(Button8)
        Controls.Add(Button7)
        Controls.Add(ButtonSub)
        Controls.Add(Button6)
        Controls.Add(Button5)
        Controls.Add(Button4)
        Controls.Add(ButtonAdd)
        Controls.Add(Button3)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(TextBox1)
        Name = "Form1"
        Text = "calculatrice"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents ButtonAdd As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents ButtonSub As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Button8 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents ButtonMul As Button
    Friend WithEvents Button0 As Button
    Friend WithEvents ButtonDot As Button
    Friend WithEvents ButtonClear As Button
    Friend WithEvents ButtonDiv As Button
    Friend WithEvents ButtonEqual As Button

End Class
