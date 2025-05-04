<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MRNGEN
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
        Me.StatusStrip1 = New System.Windows.Forms.StatusStrip()
        Me.StatusLabel = New System.Windows.Forms.ToolStripStatusLabel()
        Me.btn_exit = New System.Windows.Forms.Button()
        Me.lbl_headertext = New System.Windows.Forms.Label()
        Me.btn_info = New System.Windows.Forms.Button()
        Me.gb_1 = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btn_generate = New System.Windows.Forms.Button()
        Me.checkbox_transparency = New System.Windows.Forms.CheckBox()
        Me.StatusStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 251)
        Me.StatusStrip1.Name = "StatusStrip1"
        Me.StatusStrip1.Size = New System.Drawing.Size(451, 22)
        Me.StatusStrip1.TabIndex = 0
        Me.StatusStrip1.Text = "StatusStrip1"
        '
        'StatusLabel
        '
        Me.StatusLabel.Name = "StatusLabel"
        Me.StatusLabel.Size = New System.Drawing.Size(85, 17)
        Me.StatusLabel.Text = "Unknown Status"
        '
        'btn_exit
        '
        Me.btn_exit.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btn_exit.Location = New System.Drawing.Point(364, 210)
        Me.btn_exit.Name = "btn_exit"
        Me.btn_exit.Size = New System.Drawing.Size(75, 28)
        Me.btn_exit.TabIndex = 1
        Me.btn_exit.Text = "Exit"
        Me.btn_exit.UseVisualStyleBackColor = True
        '
        'lbl_headertext
        '
        Me.lbl_headertext.AutoSize = True
        Me.lbl_headertext.Location = New System.Drawing.Point(5, 5)
        Me.lbl_headertext.Name = "lbl_headertext"
        Me.lbl_headertext.Size = New System.Drawing.Size(312, 39)
        Me.lbl_headertext.TabIndex = 2
        Me.lbl_headertext.Text = "Medical/Staff Record Number Generator (MRNGEN) Version 0.1" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "For Internal Use Only" & _
            "" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Vero Nutrition + Wellness, LLC"
        '
        'btn_info
        '
        Me.btn_info.Location = New System.Drawing.Point(364, 12)
        Me.btn_info.Name = "btn_info"
        Me.btn_info.Size = New System.Drawing.Size(75, 28)
        Me.btn_info.TabIndex = 3
        Me.btn_info.Text = "Info..."
        Me.btn_info.UseVisualStyleBackColor = True
        '
        'gb_1
        '
        Me.gb_1.Location = New System.Drawing.Point(0, 52)
        Me.gb_1.Name = "gb_1"
        Me.gb_1.Size = New System.Drawing.Size(500, 2)
        Me.gb_1.TabIndex = 4
        Me.gb_1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 68)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(65, 13)
        Me.Label1.TabIndex = 5
        Me.Label1.Text = "Hello World!"
        '
        'btn_generate
        '
        Me.btn_generate.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btn_generate.Location = New System.Drawing.Point(278, 210)
        Me.btn_generate.Name = "btn_generate"
        Me.btn_generate.Size = New System.Drawing.Size(75, 28)
        Me.btn_generate.TabIndex = 6
        Me.btn_generate.Text = "Generate"
        Me.btn_generate.UseVisualStyleBackColor = True
        '
        'checkbox_transparency
        '
        Me.checkbox_transparency.AutoSize = True
        Me.checkbox_transparency.Location = New System.Drawing.Point(8, 210)
        Me.checkbox_transparency.Name = "checkbox_transparency"
        Me.checkbox_transparency.Size = New System.Drawing.Size(151, 17)
        Me.checkbox_transparency.TabIndex = 7
        Me.checkbox_transparency.Text = "Semi-Transparent Window"
        Me.checkbox_transparency.UseVisualStyleBackColor = True
        '
        'MRNGEN
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btn_exit
        Me.ClientSize = New System.Drawing.Size(451, 273)
        Me.Controls.Add(Me.checkbox_transparency)
        Me.Controls.Add(Me.btn_generate)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.gb_1)
        Me.Controls.Add(Me.btn_info)
        Me.Controls.Add(Me.lbl_headertext)
        Me.Controls.Add(Me.btn_exit)
        Me.Controls.Add(Me.StatusStrip1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.HelpButton = True
        Me.MaximizeBox = False
        Me.Name = "MRNGEN"
        Me.Text = "MRNGEN"
        Me.StatusStrip1.ResumeLayout(False)
        Me.StatusStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents btn_exit As System.Windows.Forms.Button
    Friend WithEvents lbl_headertext As System.Windows.Forms.Label
    Friend WithEvents btn_info As System.Windows.Forms.Button
    Friend WithEvents gb_1 As System.Windows.Forms.GroupBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btn_generate As System.Windows.Forms.Button
    Friend WithEvents checkbox_transparency As System.Windows.Forms.CheckBox

End Class
