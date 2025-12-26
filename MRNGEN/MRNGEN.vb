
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

    Private Sub btnGenerate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_generate.Click
        Dim lastName As String = tbox_surname.Text

        Dim yearStr As String = tbox_dob.Text.Trim()
        Dim year As Integer

        If yearStr.Length <> 4 OrElse Not Integer.TryParse(yearStr, year) Then
            MessageBox.Show("Enter a valid 4-digit year (YYYY).")
            tbox_surname.Focus()
            Return
        End If

        Try
            Dim id As String = IdGenerator.GenerateId(lastName, year)
            tbox_mrnoutput.Text = id
        Catch ex As Exception
            MessageBox.Show("Could not generate ID: " & ex.Message)
        End Try
    End Sub

    Private Sub btn_copyid_Click(sender As System.Object, e As System.EventArgs) Handles btn_copyid.Click
        Dim s As String = tbox_mrnoutput.Text
        If s Is Nothing OrElse s.Length = 0 Then
            MessageBox.Show("Nothing to copy.")
            StatusLabel.Text = "No text to copy"
            Return
        End If

        My.Computer.Clipboard.SetText(s)
    End Sub

    Private Sub btn_decode_Click(sender As System.Object, e As System.EventArgs) Handles btn_decode.Click

        Dim id As String = tbox_source.Text.Trim()

        Dim decoded As IdDecoder.DecodedId
        If Not IdDecoder.TryDecode(id, decoded) Then
            MessageBox.Show("Invalid ID (must be 8 digits and pass check digit).", "Decode", MessageBoxButtons.OK, MessageBoxIcon.Error)
            tbox_reversename.Text = ""
            tbox_reverseyear.Text = ""
            Return
        End If

        ' Decoded 2-letter last-name prefix (A-Z)
        tbox_reversename.Text = decoded.LastNameLetters2

        ' Decoded 4-digit year
        tbox_reverseyear.Text = decoded.BirthYear.ToString("0000")
    End Sub
End Class