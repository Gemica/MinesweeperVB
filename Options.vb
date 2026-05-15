Public Class Options
    Public nivelSeleccionado As String = "Beginner"
    Public nivelMines = 10 'predeterminados
    Public btnfilas = 6 'predetermminados
    Public btncolumnas = 6 'predeterminados
    Private Sub BtnOk_Click(sender As Object, e As EventArgs) Handles BtnOk.Click
        If RbBeginner.Checked Then
            nivelSeleccionado = "Beginner"
            nivelMines = 10
            btnfilas = 7
            btncolumnas = 7
        End If
        If RbIntermediate.Checked Then
            nivelSeleccionado = "Intermediate"
            nivelMines = 40
            btnfilas = 16
            btncolumnas = 16
        End If
        If RbAdvanced.Checked Then
            nivelSeleccionado = "Advanced"
            nivelMines = 99
            btnfilas = 24
            btncolumnas = 24
        End If

        DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub BntCancel_Click(sender As Object, e As EventArgs) Handles BntCancel.Click
        nivelSeleccionado = "Beginner"
        nivelMines = 10
        btnfilas = 6
        btncolumnas = 6
        DialogResult = DialogResult.Cancel
        Close()
    End Sub
End Class