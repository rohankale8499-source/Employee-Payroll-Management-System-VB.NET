Public Class Form1

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        frmSalary.Show()
        Me.Hide()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtName.Clear()
        cmbDesignation.SelectedIndex = -1
        txtBasicPay.Clear()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cmbDesignation.Items.Add("Manager")
        cmbDesignation.Items.Add("Clerk")
        cmbDesignation.Items.Add("Technician")
        cmbDesignation.Items.Add("Accountant")
        cmbDesignation.Items.Add("Engineer")
    End Sub

End Class
