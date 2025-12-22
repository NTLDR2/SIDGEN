
Public Class Mrngen





    Private Sub MRNGEN_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnexit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_exit.Click
        Me.Close()
    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub btn_info_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_info.Click

    End Sub

    Private Sub btn_info_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_info.GotFocus
        StatusLabel.Text = "Show detailed information about MRNGEN application"
    End Sub

    Private Sub btn_info_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_info.LostFocus
        StatusLabel.Text = ""
    End Sub

    Private Sub checkbox_transparency_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles checkbox_transparency.CheckedChanged
        If Me.checkbox_transparency.CheckState = CheckState.Checked Then
            Me.Opacity = 0.5
        End If
        If Me.checkbox_transparency.CheckState = CheckState.Unchecked Then
            Me.Opacity = 1.0
        End If
    End Sub

    Private Sub btn_exit_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_exit.GotFocus
        StatusLabel.Text = "Exit the MRNGEN application"
    End Sub

    Private Sub btn_exit_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles btn_exit.LostFocus
        StatusLabel.Text = ""
    End Sub

    Private Sub Label2_Click(sender As System.Object, e As System.EventArgs)

    End Sub

    Private Sub Label4_Click(sender As System.Object, e As System.EventArgs)

    End Sub

    Private Sub Label5_Click(sender As System.Object, e As System.EventArgs) Handles Label5.Click

    End Sub

    Private Sub Label10_Click(sender As System.Object, e As System.EventArgs) Handles Label10.Click

    End Sub

    Private Sub btn_generate_Click(sender As System.Object, e As System.EventArgs) Handles btn_generate.Click

    End Sub

End Class