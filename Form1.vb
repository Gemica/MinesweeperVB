Public Class Form1
    Private vMines(,) As Integer ' Vector para almacenar minas
    Private revealedCount As Integer 'Contador de casillas descubiertas
    Private markedBombs As Integer ' Contador de bombas marcadas
    ' Private Const TotalMines As Integer = 10 ' Total de minas a colocar
    Public nivelMines As Integer
    Public btnfilas As Integer
    Public btncolumnas As Integer
    Private bombsImages(,) As Button  'Vector para almacenar bombas
    Private showBombs As Boolean = False ' Estado para alternar visibilidad de bombas

    'Elige nivel antes de comenzar la partida
    Private Sub ChoseLevel(nivel As String)
        Select Case nivel
            Case "Beginner"
                nivelMines = 10
                btnfilas = 7
                btncolumnas = 7
            Case "Intermediate"
                nivelMines = 40
                btnfilas = 16
                btncolumnas = 16
            Case "Advanced"
                nivelMines = 99
                btnfilas = 24
                btncolumnas = 24

        End Select
    End Sub
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Configurar la barra de estado
        Dim bombsStatusLabel As New ToolStripStatusLabel("Bombs: " & nivelMines)
        StatusStrip1.Items.Add(bombsStatusLabel)
        markedBombs = 0 ' Reiniciar el contador de bombas marcadas

    End Sub
    Private Sub NewGameToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NewGameToolStripMenuItem.Click
        ' Mostrar el formulario de selección de nivel
        If Options.ShowDialog() = DialogResult.OK Then
            ChoseLevel(Options.nivelSeleccionado)
        Else
            ChoseLevel("Beginner") ' Nivel predeterminado si cancela
        End If

        DeleteControls() ' Elimina todos los botones dinámicos del formulario
        CreateButtons() ' Crea un nuevo tablero
        CreateImagesBombs() ' Crea los PictureBox para las bombas
        ResetMines() ' Reinicia el array de minas
        PutMines() ' Coloca nuevas minas
        AssignBombImages()
        revealedCount = 0 ' Reinicia el contador de casillas descubiertas
        markedBombs = 0 ' Reinicia el contador de bombas marcadas
        UpdateStatusBar() ' Actualiza la barra de estado
    End Sub

    Private Sub CreateButtons()

        'Tamaño y espacio de los botones
        Dim buttonSize As Integer = 30
        Dim spacing As Integer = 5
        Dim menuHeight As Integer = MenuStrip1.Height ' Espacio ocupado por el MenuStrip
        Dim leftMargin As Integer = 20

        'crea filas y columnas según nivel elegido
        For i As Integer = 0 To btnfilas - 1
            For j As Integer = 0 To btncolumnas - 1
                Dim btn As New Button() 'variable para casillas
                'Propiedades
                btn.Name = $"button{i}{j}"
                btn.Text = ""
                btn.Width = buttonSize
                btn.Height = buttonSize

                'Ubicación
                btn.Left = leftMargin + j * (buttonSize + spacing)
                btn.Top = menuHeight + i * (buttonSize + spacing)
                btn.Tag = New Tuple(Of Point, Boolean)(New Point(i, j), False) 'Para saber si el bótón está marcado o no

                AddHandler btn.MouseDown, AddressOf Button_MouseDown
                AddHandler btn.Click, AddressOf Button_Click
                Me.Controls.Add(btn)

            Next
        Next
    End Sub

    'Reinicia el tablero de minas
    Private Sub ResetMines()
        ReDim vMines(btnfilas - 1, btncolumnas - 1) ' Redimensionar array
        For i As Integer = 0 To btnfilas - 1
            For j As Integer = 0 To btncolumnas - 1
                vMines(i, j) = 0
            Next
        Next
    End Sub

    Private Sub PutMines()
        Dim rnd As New Random()
        Dim minesPlaced As Integer = 0

        ' Colocar TotalMines de forma aleatoria
        While minesPlaced < nivelMines
            Dim row As Integer = rnd.Next(0, btnfilas)
            Dim col As Integer = rnd.Next(0, btncolumnas)

            'Solo coloca una mina si el botón no tiene una
            If vMines(row, col) = 0 Then
                vMines(row, col) = -1 ' Colocar mina
                minesPlaced += 1
            End If
        End While

    End Sub

    'Elimina los botones creados en tiempo de ejecución
    Private Sub DeleteControls()
        For i As Integer = Me.Controls.Count - 1 To 0 Step -1
            If TypeOf Me.Controls(i) Is Button Then
                Me.Controls.RemoveAt(i)
            End If
        Next
    End Sub


    Private Sub Button_MouseDown(sender As Object, e As MouseEventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim tagData As Tuple(Of Point, Boolean) = CType(btn.Tag, Tuple(Of Point, Boolean))
        Dim pos As Point = tagData.Item1
        Dim isMarked As Boolean = tagData.Item2 ' Estado actual del botón (marcado o no)

        If e.Button = MouseButtons.Right Then
            ' Alternar estado de marcar con el botón derecho  - NO ME FUNCIONA
            If Not isMarked Then
                ' Marcar como bomba
                btn.BackgroundImage = My.Resources.x ' Mostrar imagen de bomba marcada
                btn.BackgroundImageLayout = ImageLayout.Stretch
                btn.Enabled = False ' Desactivar clic izquierdo
                markedBombs += 1 ' Incrementar contador de bombas marcadas
                btn.Tag = New Tuple(Of Point, Boolean)(pos, True) ' Actualizar estado a marcado
            End If
            If isMarked Then
                ' Desmarcar la casilla
                btn.BackgroundImage = Nothing ' Eliminar la imagen
                'btn.BackgroundImage = My.Resources.clear
                btn.Enabled = True ' Reactivar clic izquierdo
                markedBombs -= 1  'Disminuir el contador de bombas marcadas
                btn.Tag = New Tuple(Of Point, Boolean)(pos, False) ' Actualizar estado a no marcado
            End If

            ' Actualizar la barra de estado
            UpdateStatusBar()
        End If


    End Sub

    'Evento click para los botones
    Private Sub Button_Click(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim tagData = CType(btn.Tag, Tuple(Of Point, Boolean))
        Dim pos As Point = tagData.Item1
        Dim isMarked As Boolean = tagData.Item2 ' Verificar si el botón está marcado como bomba

        ' No hacer nada si la casilla está marcada como bomba
        If isMarked Then
            Return
        End If

        Dim row As Integer = pos.X
        Dim col As Integer = pos.Y

        ' Verificar si hay una mina en la casilla
        If vMines(row, col) = -1 Then
            ' Mostrar mina y finalizar juego
            btn.BackgroundImage = My.Resources.mine
            btn.BackgroundImageLayout = ImageLayout.Stretch
            Dim result As DialogResult = MessageBox.Show("You lost! Do you want to play again?", "Information", MessageBoxButtons.YesNo)
            If result = DialogResult.Yes Then
                NewGameToolStripMenuItem.PerformClick()
            Else
                Application.Exit()
            End If
        Else
            ' Calcular el número de minas alrededor
            Dim mineCount As Integer = CheckAround(row, col)

            If mineCount = 0 Then
                ' Si no hay minas alrededor, mostrar imagen de casilla vacía
                btn.BackgroundImage = My.Resources.clear
            Else
                ' Mostrar el número correspondiente (x1, x2, etc.) como imagen
                btn.BackgroundImage = CType(My.Resources.ResourceManager.GetObject($"_{mineCount}"), Image)
            End If

            btn.BackgroundImageLayout = ImageLayout.Stretch
            btn.Enabled = False ' Deshabilitar el botón
            revealedCount += 1 ' Incrementar contador de casillas descubiertas
            CheckWin() ' Verificar si el jugador ha ganado
        End If

        ' Depuración: Imprimir coordenadas y valor de vMines
        Debug.WriteLine($"Botón pulsado: ({row}, {col}), Valor en vMines: {vMines(row, col)}")

    End Sub

    'Devuelve el total de minas que una casilla tiene a su alrededor
    Private Function CheckAround(myrow As Integer, mycol As Integer) As Integer
        Dim total As Integer = 0
        For z = -1 To 1
            If Not (((myrow + z) < 0) Or ((myrow + z) > btnfilas - 1)) Then
                For s = -1 To 1
                    If Not (((mycol + s) < 0) Or ((mycol + s) > btncolumnas - 1)) Then
                        If Not ((z = 0) And (s = 0)) Then
                            If (vMines(myrow + z, mycol + s) = -1) Then
                                total = total + 1
                            End If
                        End If
                    End If
                Next s
            End If
        Next z
        Return total
    End Function
    Private Sub UpdateStatusBar()
        Dim bombsRemaining As Integer = nivelMines - markedBombs
        StatusStrip1.Items(0).Text = "Bombs: " & bombsRemaining
    End Sub

    'Si todas las casillas están descubiertas menos las minas, gana la partida y opción de empezar o no
    Private Sub CheckWin()
        Dim totalSafeCells As Integer = (btnfilas * btncolumnas) - nivelMines
        If revealedCount = totalSafeCells Then
            MessageBox.Show("You have win! Do you want to play again?", "Win", MessageBoxButtons.YesNo)

            If DialogResult.Yes Then
                NewGameToolStripMenuItem.PerformClick()
            Else
                Application.Exit()
            End If
        End If
    End Sub

    'Nos muestra donde se encuentran las bombas
    Private Sub CreateImagesBombs()
        ' Redimensionar el array de PictureBox
        ReDim bombsImages(btnfilas - 1, btncolumnas - 1)

        ' Crear los botones
        Dim buttonSize As Integer = 30
        Dim spacing As Integer = 5
        Dim menuHeight As Integer = MenuStrip1.Height
        Dim leftMargin As Integer = 20

        For i As Integer = 0 To btnfilas - 1
            For j As Integer = 0 To btncolumnas - 1
                Dim btn As New Button With {
                .Name = $"bombbutton{i}{j}",
                .Width = buttonSize,
                .Height = buttonSize,
                .Left = leftMargin + j * (buttonSize + spacing),
                .Top = menuHeight + i * (buttonSize + spacing),
                .Visible = False, ' Inicialmente oculto
                .Enabled = False, ' Los botones de las bombas no serán interactivos
                .BackColor = Color.Transparent
            }

                ' Añadir el PictureBox al formulario
                Me.Controls.Add(btn)
                bombsImages(i, j) = btn
            Next
        Next
    End Sub

    'Le asigna la bomba
    Private Sub AssignBombImages()
        For i As Integer = 0 To btnfilas - 1
            For j As Integer = 0 To btncolumnas - 1
                If bombsImages(i, j) IsNot Nothing Then ' Verificar que el PictureBox existe
                    If vMines(i, j) = -1 Then
                        bombsImages(i, j).BackgroundImage = My.Resources.x ' Asignar imagen de bomba
                        bombsImages(i, j).BackgroundImageLayout = ImageLayout.Stretch
                    Else
                        bombsImages(i, j).BackgroundImage = Nothing ' No hay imagen si no es bomba
                    End If
                End If
            Next
        Next
    End Sub

    'Opción del menu para mostrar bombas y cambiarle el nombre al menu
    Private Sub ShowBombsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ShowBomnsToolStripMenuItem.Click
        showBombs = Not showBombs ' Alternar estado

        For i As Integer = 0 To btnfilas - 1
            For j As Integer = 0 To btncolumnas - 1
                If bombsImages(i, j) IsNot Nothing Then
                    bombsImages(i, j).Visible = showBombs ' Alternar visibilidad de los botones de las bombas
                End If

                ' También ocultar o mostrar los botones principales
                Dim buttonName = $"button{i}{j}"
                Dim btn = Me.Controls.OfType(Of Button).FirstOrDefault(Function(b) b.Name = buttonName)
                If btn IsNot Nothing Then
                    btn.Visible = Not showBombs
                End If
            Next
        Next

        ' Cambiar el texto del menú
        ShowBomnsToolStripMenuItem.Text = If(showBombs, "Hide bombs", "Show bombs")
    End Sub



    Private Sub QuitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles QuitToolStripMenuItem.Click
        Close()
    End Sub
End Class
