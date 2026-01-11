Public Class frmSalary

    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click
        Try
            Dim empName As String = Form1.txtName.Text
            Dim designation As String = Form1.cmbDesignation.Text
            Dim basicPay As Double = Val(Form1.txtBasicPay.Text)
            Dim allowance As Double = Val(txtAllowance.Text)
            Dim deduction As Double = Val(txtDeduction.Text)

            Dim netPay As Double = basicPay + allowance - deduction
            txtNetPay.Text = netPay.ToString("0.00")

            rtbPayslip.Text =
                "***** Employee Payslip *****" & vbCrLf &
                "Name: " & empName & vbCrLf &
                "Designation: " & designation & vbCrLf &
                "Basic Pay: " & basicPay & vbCrLf &
                "Allowance: " & allowance & vbCrLf &
                "Deduction: " & deduction & vbCrLf &
                "Net Pay: " & netPay & vbCrLf &
                "****************************"

        Catch ex As Exception
            MessageBox.Show("Please enter valid numeric values.", "Input Error")
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtAllowance.Clear()
        txtDeduction.Clear()
        txtNetPay.Clear()
        rtbPayslip.Clear()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim sfd As New SaveFileDialog
        sfd.Filter = "Text Files|*.txt"
        If sfd.ShowDialog() = DialogResult.OK Then
            System.IO.File.WriteAllText(sfd.FileName, rtbPayslip.Text)
            MessageBox.Show("Payslip saved successfully!", "Saved")
        End If
    End Sub

End Class
