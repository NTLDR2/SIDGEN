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
        Me.btn_generate = New System.Windows.Forms.Button()
        Me.checkbox_transparency = New System.Windows.Forms.CheckBox()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.page1_generate = New System.Windows.Forms.TabPage()
        Me.page2_reverselookup = New System.Windows.Forms.TabPage()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.tbox_dob = New System.Windows.Forms.MaskedTextBox()
        Me.tbox_mrnoutput = New System.Windows.Forms.TextBox()
        Me.tbox_surname = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.MaskedTextBox1 = New System.Windows.Forms.MaskedTextBox()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.StatusStrip1.SuspendLayout()
        Me.TabControl1.SuspendLayout()
        Me.page1_generate.SuspendLayout()
        Me.page2_reverselookup.SuspendLayout()
        Me.SuspendLayout()
        '
        'StatusStrip1
        '
        Me.StatusStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.StatusLabel})
        Me.StatusStrip1.Location = New System.Drawing.Point(0, 265)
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
        Me.btn_exit.Location = New System.Drawing.Point(364, 227)
        Me.btn_exit.Name = "btn_exit"
        Me.btn_exit.Size = New System.Drawing.Size(75, 25)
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
        Me.btn_info.Size = New System.Drawing.Size(75, 25)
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
        'btn_generate
        '
        Me.btn_generate.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btn_generate.Location = New System.Drawing.Point(343, 42)
        Me.btn_generate.Name = "btn_generate"
        Me.btn_generate.Size = New System.Drawing.Size(75, 25)
        Me.btn_generate.TabIndex = 6
        Me.btn_generate.Text = "Generate"
        Me.btn_generate.UseVisualStyleBackColor = True
        '
        'checkbox_transparency
        '
        Me.checkbox_transparency.AutoSize = True
        Me.checkbox_transparency.Location = New System.Drawing.Point(8, 232)
        Me.checkbox_transparency.Name = "checkbox_transparency"
        Me.checkbox_transparency.Size = New System.Drawing.Size(151, 17)
        Me.checkbox_transparency.TabIndex = 7
        Me.checkbox_transparency.Text = "Semi-Transparent Window"
        Me.checkbox_transparency.UseVisualStyleBackColor = True
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.page1_generate)
        Me.TabControl1.Controls.Add(Me.page2_reverselookup)
        Me.TabControl1.Location = New System.Drawing.Point(7, 60)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(432, 155)
        Me.TabControl1.TabIndex = 8
        '
        'page1_generate
        '
        Me.page1_generate.Controls.Add(Me.Button1)
        Me.page1_generate.Controls.Add(Me.Label5)
        Me.page1_generate.Controls.Add(Me.Label4)
        Me.page1_generate.Controls.Add(Me.Label3)
        Me.page1_generate.Controls.Add(Me.btn_generate)
        Me.page1_generate.Controls.Add(Me.Label2)
        Me.page1_generate.Controls.Add(Me.tbox_dob)
        Me.page1_generate.Controls.Add(Me.tbox_mrnoutput)
        Me.page1_generate.Controls.Add(Me.tbox_surname)
        Me.page1_generate.Controls.Add(Me.Label1)
        Me.page1_generate.Location = New System.Drawing.Point(4, 22)
        Me.page1_generate.Name = "page1_generate"
        Me.page1_generate.Padding = New System.Windows.Forms.Padding(3)
        Me.page1_generate.Size = New System.Drawing.Size(424, 129)
        Me.page1_generate.TabIndex = 0
        Me.page1_generate.Text = "Generate"
        Me.page1_generate.UseVisualStyleBackColor = True
        '
        'page2_reverselookup
        '
        Me.page2_reverselookup.Controls.Add(Me.Button4)
        Me.page2_reverselookup.Controls.Add(Me.Button2)
        Me.page2_reverselookup.Controls.Add(Me.Label7)
        Me.page2_reverselookup.Controls.Add(Me.Label8)
        Me.page2_reverselookup.Controls.Add(Me.Button3)
        Me.page2_reverselookup.Controls.Add(Me.Label9)
        Me.page2_reverselookup.Controls.Add(Me.MaskedTextBox1)
        Me.page2_reverselookup.Controls.Add(Me.TextBox1)
        Me.page2_reverselookup.Controls.Add(Me.TextBox2)
        Me.page2_reverselookup.Controls.Add(Me.Label10)
        Me.page2_reverselookup.Location = New System.Drawing.Point(4, 22)
        Me.page2_reverselookup.Name = "page2_reverselookup"
        Me.page2_reverselookup.Padding = New System.Windows.Forms.Padding(3)
        Me.page2_reverselookup.Size = New System.Drawing.Size(424, 129)
        Me.page2_reverselookup.TabIndex = 1
        Me.page2_reverselookup.Text = "Reverse Lookup"
        Me.page2_reverselookup.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(3, 75)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(95, 13)
        Me.Label4.TabIndex = 20
        Me.Label4.Text = "MRN/SID Number"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(234, 26)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(66, 13)
        Me.Label3.TabIndex = 19
        Me.Label3.Text = "Date of Birth"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(5, 26)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(100, 13)
        Me.Label2.TabIndex = 18
        Me.Label2.Text = "Lastname/Surname"
        '
        'tbox_dob
        '
        Me.tbox_dob.Font = New System.Drawing.Font("Consolas", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tbox_dob.Location = New System.Drawing.Point(237, 42)
        Me.tbox_dob.Mask = "00/00/0000"
        Me.tbox_dob.MinimumSize = New System.Drawing.Size(0, 24)
        Me.tbox_dob.Name = "tbox_dob"
        Me.tbox_dob.Size = New System.Drawing.Size(100, 25)
        Me.tbox_dob.TabIndex = 17
        Me.tbox_dob.ValidatingType = GetType(Date)
        '
        'tbox_mrnoutput
        '
        Me.tbox_mrnoutput.Font = New System.Drawing.Font("Consolas", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tbox_mrnoutput.Location = New System.Drawing.Point(6, 91)
        Me.tbox_mrnoutput.MinimumSize = New System.Drawing.Size(0, 24)
        Me.tbox_mrnoutput.Name = "tbox_mrnoutput"
        Me.tbox_mrnoutput.ReadOnly = True
        Me.tbox_mrnoutput.Size = New System.Drawing.Size(150, 25)
        Me.tbox_mrnoutput.TabIndex = 16
        Me.tbox_mrnoutput.Text = "562434"
        '
        'tbox_surname
        '
        Me.tbox_surname.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.tbox_surname.Font = New System.Drawing.Font("Consolas", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tbox_surname.Location = New System.Drawing.Point(8, 42)
        Me.tbox_surname.MinimumSize = New System.Drawing.Size(0, 24)
        Me.tbox_surname.Name = "tbox_surname"
        Me.tbox_surname.Size = New System.Drawing.Size(223, 25)
        Me.tbox_surname.TabIndex = 15
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(5, 6)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(336, 13)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "First, enter the name and date of birth, then click the Generate button."
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(253, 90)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(165, 26)
        Me.Label5.TabIndex = 21
        Me.Label5.Text = "Then copy the MRN/SID number" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "output to the relevant application."
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(162, 91)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 25)
        Me.Button1.TabIndex = 22
        Me.Button1.Text = "Copy"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(163, 42)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(75, 25)
        Me.Button2.TabIndex = 32
        Me.Button2.Text = "Lookup"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(4, 26)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(95, 13)
        Me.Label7.TabIndex = 30
        Me.Label7.Text = "MRN/SID Number"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(284, 75)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(66, 13)
        Me.Label8.TabIndex = 29
        Me.Label8.Text = "Date of Birth"
        '
        'Button3
        '
        Me.Button3.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Button3.Location = New System.Drawing.Point(393, 91)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(25, 25)
        Me.Button3.TabIndex = 23
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(5, 75)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(100, 13)
        Me.Label9.TabIndex = 28
        Me.Label9.Text = "Lastname/Surname"
        '
        'MaskedTextBox1
        '
        Me.MaskedTextBox1.Font = New System.Drawing.Font("Consolas", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaskedTextBox1.Location = New System.Drawing.Point(287, 91)
        Me.MaskedTextBox1.Mask = "00/00/0000"
        Me.MaskedTextBox1.MinimumSize = New System.Drawing.Size(0, 24)
        Me.MaskedTextBox1.Name = "MaskedTextBox1"
        Me.MaskedTextBox1.ReadOnly = True
        Me.MaskedTextBox1.Size = New System.Drawing.Size(100, 25)
        Me.MaskedTextBox1.TabIndex = 27
        Me.MaskedTextBox1.ValidatingType = GetType(Date)
        '
        'TextBox1
        '
        Me.TextBox1.Font = New System.Drawing.Font("Consolas", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(7, 42)
        Me.TextBox1.MinimumSize = New System.Drawing.Size(0, 24)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(150, 25)
        Me.TextBox1.TabIndex = 26
        Me.TextBox1.Text = "562434"
        '
        'TextBox2
        '
        Me.TextBox2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TextBox2.Font = New System.Drawing.Font("Consolas", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox2.Location = New System.Drawing.Point(8, 91)
        Me.TextBox2.MinimumSize = New System.Drawing.Size(0, 24)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.ReadOnly = True
        Me.TextBox2.Size = New System.Drawing.Size(236, 25)
        Me.TextBox2.TabIndex = 25
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(5, 6)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(352, 13)
        Me.Label10.TabIndex = 24
        Me.Label10.Text = "First, enter the MRN/SID number, then click Lookup to reverse generate."
        '
        'Button4
        '
        Me.Button4.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Button4.Location = New System.Drawing.Point(250, 91)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(25, 25)
        Me.Button4.TabIndex = 33
        Me.Button4.UseVisualStyleBackColor = True
        '
        'MRNGEN
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btn_exit
        Me.ClientSize = New System.Drawing.Size(451, 287)
        Me.Controls.Add(Me.TabControl1)
        Me.Controls.Add(Me.checkbox_transparency)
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
        Me.TabControl1.ResumeLayout(False)
        Me.page1_generate.ResumeLayout(False)
        Me.page1_generate.PerformLayout()
        Me.page2_reverselookup.ResumeLayout(False)
        Me.page2_reverselookup.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents StatusStrip1 As System.Windows.Forms.StatusStrip
    Friend WithEvents StatusLabel As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents btn_exit As System.Windows.Forms.Button
    Friend WithEvents lbl_headertext As System.Windows.Forms.Label
    Friend WithEvents btn_info As System.Windows.Forms.Button
    Friend WithEvents gb_1 As System.Windows.Forms.GroupBox
    Friend WithEvents btn_generate As System.Windows.Forms.Button
    Friend WithEvents checkbox_transparency As System.Windows.Forms.CheckBox
    Friend WithEvents TabControl1 As System.Windows.Forms.TabControl
    Friend WithEvents page1_generate As System.Windows.Forms.TabPage
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents tbox_dob As System.Windows.Forms.MaskedTextBox
    Friend WithEvents tbox_mrnoutput As System.Windows.Forms.TextBox
    Friend WithEvents tbox_surname As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents page2_reverselookup As System.Windows.Forms.TabPage
    Friend WithEvents Button2 As System.Windows.Forms.Button
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Button3 As System.Windows.Forms.Button
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents MaskedTextBox1 As System.Windows.Forms.MaskedTextBox
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents TextBox2 As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Button4 As System.Windows.Forms.Button

End Class
