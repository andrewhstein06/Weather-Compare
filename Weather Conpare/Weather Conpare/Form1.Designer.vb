<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtinput = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lbloutput = New System.Windows.Forms.Label()
        Me.btnmessage = New System.Windows.Forms.Button()
        Me.btnSelect = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(26, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(181, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Please enter the tempature in celcius"
        '
        'txtinput
        '
        Me.txtinput.BackColor = System.Drawing.Color.Cyan
        Me.txtinput.Location = New System.Drawing.Point(63, 48)
        Me.txtinput.Name = "txtinput"
        Me.txtinput.Size = New System.Drawing.Size(100, 20)
        Me.txtinput.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(35, 5)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(164, 24)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Weather Compare"
        '
        'lbloutput
        '
        Me.lbloutput.AutoSize = True
        Me.lbloutput.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbloutput.Location = New System.Drawing.Point(6, 99)
        Me.lbloutput.Name = "lbloutput"
        Me.lbloutput.Size = New System.Drawing.Size(0, 15)
        Me.lbloutput.TabIndex = 3
        '
        'btnmessage
        '
        Me.btnmessage.BackColor = System.Drawing.Color.Cyan
        Me.btnmessage.Location = New System.Drawing.Point(115, 68)
        Me.btnmessage.Name = "btnmessage"
        Me.btnmessage.Size = New System.Drawing.Size(98, 23)
        Me.btnmessage.TabIndex = 4
        Me.btnmessage.Text = "If/ElseIf"
        Me.btnmessage.UseVisualStyleBackColor = False
        '
        'btnSelect
        '
        Me.btnSelect.BackColor = System.Drawing.Color.Cyan
        Me.btnSelect.Location = New System.Drawing.Point(14, 68)
        Me.btnSelect.Name = "btnSelect"
        Me.btnSelect.Size = New System.Drawing.Size(98, 23)
        Me.btnSelect.TabIndex = 5
        Me.btnSelect.Text = "Select Case"
        Me.btnSelect.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkGray
        Me.ClientSize = New System.Drawing.Size(228, 120)
        Me.Controls.Add(Me.btnSelect)
        Me.Controls.Add(Me.btnmessage)
        Me.Controls.Add(Me.lbloutput)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtinput)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Weather Compare"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents txtinput As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents lbloutput As Label
    Friend WithEvents btnmessage As Button
    Friend WithEvents btnSelect As Button
End Class
