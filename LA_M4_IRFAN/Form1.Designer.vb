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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        txtTugas = New TextBox()
        txtUTS = New TextBox()
        txtUAS = New TextBox()
        cmbPenilaian = New ComboBox()
        btnHitung = New Button()
        Label5 = New Label()
        LblHasil = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(244, 84)
        Label1.Name = "Label1"
        Label1.Size = New Size(72, 15)
        Label1.TabIndex = 0
        Label1.Text = "Nilai Tugas :"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(244, 116)
        Label2.Name = "Label2"
        Label2.Size = New Size(61, 15)
        Label2.TabIndex = 1
        Label2.Text = "Nilai UTS :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(244, 148)
        Label3.Name = "Label3"
        Label3.Size = New Size(62, 15)
        Label3.TabIndex = 2
        Label3.Text = "Nilai UAS :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(244, 183)
        Label4.Name = "Label4"
        Label4.Size = New Size(55, 15)
        Label4.TabIndex = 3
        Label4.Text = "Penilaian"
        ' 
        ' txtTugas
        ' 
        txtTugas.Location = New Point(357, 81)
        txtTugas.Name = "txtTugas"
        txtTugas.Size = New Size(138, 23)
        txtTugas.TabIndex = 4
        ' 
        ' txtUTS
        ' 
        txtUTS.Location = New Point(357, 113)
        txtUTS.Name = "txtUTS"
        txtUTS.Size = New Size(138, 23)
        txtUTS.TabIndex = 5
        ' 
        ' txtUAS
        ' 
        txtUAS.Location = New Point(357, 145)
        txtUAS.Name = "txtUAS"
        txtUAS.Size = New Size(138, 23)
        txtUAS.TabIndex = 6
        ' 
        ' cmbPenilaian
        ' 
        cmbPenilaian.FormattingEnabled = True
        cmbPenilaian.Items.AddRange(New Object() {"Angka", "Grade"})
        cmbPenilaian.Location = New Point(357, 180)
        cmbPenilaian.Name = "cmbPenilaian"
        cmbPenilaian.Size = New Size(134, 23)
        cmbPenilaian.TabIndex = 7
        ' 
        ' btnHitung
        ' 
        btnHitung.Location = New Point(357, 231)
        btnHitung.Name = "btnHitung"
        btnHitung.Size = New Size(91, 34)
        btnHitung.TabIndex = 8
        btnHitung.Text = "Hitung"
        btnHitung.UseVisualStyleBackColor = True
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(244, 286)
        Label5.Name = "Label5"
        Label5.Size = New Size(44, 15)
        Label5.TabIndex = 9
        Label5.Text = "Hasil ="
        ' 
        ' LblHasil
        ' 
        LblHasil.AutoSize = True
        LblHasil.Location = New Point(294, 286)
        LblHasil.Name = "LblHasil"
        LblHasil.Size = New Size(0, 15)
        LblHasil.TabIndex = 10
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(LblHasil)
        Controls.Add(Label5)
        Controls.Add(btnHitung)
        Controls.Add(cmbPenilaian)
        Controls.Add(txtUAS)
        Controls.Add(txtUTS)
        Controls.Add(txtTugas)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtTugas As TextBox
    Friend WithEvents txtUTS As TextBox
    Friend WithEvents txtUAS As TextBox
    Friend WithEvents cmbPenilaian As ComboBox
    Friend WithEvents btnHitung As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents LblHasil As Label

End Class
