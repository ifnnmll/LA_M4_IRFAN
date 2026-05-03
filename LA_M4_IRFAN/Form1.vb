Public Class Form1
    Private Sub btnHitung_Click(sender As Object, e As EventArgs) Handles btnHitung.Click
        Dim Tugas As Double
        Dim UTS As Double
        Dim UAS As Double
        Dim Hasil As Double
        Dim Grade As String

        Tugas = CDbl(txtTugas.Text)
        UTS = CDbl(txtUTS.Text)
        UAS = CDbl(txtUAS.Text)
        Hasil = (Tugas * 0.3) + (UTS * 0.3) + (UAS * 0.4)

        If Hasil >= 85 Then
            Grade = "A"
        ElseIf Hasil >= 75 Then
            Grade = "B"
        ElseIf Hasil >= 65 Then
            Grade = "C"
        ElseIf Hasil < 50 Then
            Grade = "D"
        Else
            Grade = "E"
        End If

        If cmbPenilaian.Text = "Angka" Then
            LblHasil.Text = Hasil.ToString("F2")
        ElseIf cmbPenilaian.Text = "Grade" Then
            LblHasil.Text = Grade
        Else
            MessageBox.Show("Pilih jenis output dulu!")
        End If
    End Sub

End Class
