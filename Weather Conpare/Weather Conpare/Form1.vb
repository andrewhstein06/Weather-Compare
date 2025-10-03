Option Strict On
Public Class Form1
    Private Sub btnmessage_Click(sender As Object, e As EventArgs) Handles btnmessage.Click
        If IsNumeric(txtinput.Text) Then
            Dim decCelsius As Decimal
            Dim strCelsius As String
            Dim decFahrenheit As Decimal
            strCelsius = txtinput.Text
            decCelsius = Convert.ToDecimal(strCelsius)
            decFahrenheit = Convert.ToDecimal(decCelsius * 1.8 - 32)

            If decFahrenheit > 85 Then
                lbloutput.Text = "Hope you have AC."
            ElseIf decFahrenheit > 76 Then
                lbloutput.Text = "Find a swimming pool."
            ElseIf decFahrenheit > 66 Then
                lbloutput.Text = "It’s San Diego weather!"
            ElseIf decFahrenheit > 56 Then
                lbloutput.Text = "Open the windows and get outside"
            ElseIf decFahrenheit > 46 Then
                lbloutput.Text = "Spring can’t be too far away"
            ElseIf decFahrenheit > 33 Then
                lbloutput.Text = "At least it’s not freezing"
            Else
                lbloutput.Text = "It’s way too cold!"
            End If
        Else
            MsgBox("Enter A Numeric Value", MsgBoxStyle.Critical, "Input Error")
        End If
    End Sub

    Private Sub btnSelect_Click(sender As Object, e As EventArgs) Handles btnSelect.Click
        If IsNumeric(txtinput.Text) Then
            Dim decCelsius As Decimal
            Dim strCelsius As String
            Dim decFahrenheit As Decimal
            strCelsius = txtinput.Text
            decCelsius = Convert.ToDecimal(strCelsius)
            decFahrenheit = Convert.ToDecimal(decCelsius * 1.8 - 32)

            Select Case decFahrenheit
                Case > 85
                    lbloutput.Text = "Hope you have AC."
                Case > 76
                    lbloutput.Text = "Find a swimming pool."
                Case > 66
                    lbloutput.Text = "It’s San Diego weather!"
                Case > 56
                    lbloutput.Text = "Open the windows and get outside"
                Case > 46
                    lbloutput.Text = "Spring can’t be too far away"
                Case > 33
                    lbloutput.Text = "At least it’s not freezing"
                Case <= 32
                    lbloutput.Text = "It’s way too cold!"
            End Select
        Else
            MsgBox("Enter A Numeric Value", MsgBoxStyle.Critical, "Input Error")
        End If
    End Sub
End Class
