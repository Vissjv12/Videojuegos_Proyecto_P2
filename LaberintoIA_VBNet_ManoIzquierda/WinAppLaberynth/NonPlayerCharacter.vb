Imports System
Imports System.Drawing
Imports System.Threading
Imports System.Windows.Forms

Namespace WinAppLaberynth

    Public Enum Direction
        Up      ' 0 (Field)
        Down    ' 1 (Field)
        Left    ' 2 (Field)
        Right   ' 3 (Field)
    End Enum

    Friend Class NonPlayerCharacter ' NPC (Computer AI) - Regla de la Mano Izquierda

        ' Data Members - Atributes.
        Private mMatrix As Integer(,)
        Private mRow, mColumn As Integer
        Private mM, mN As Integer

        Private mDirection As Direction
        Private mMiliseconds As Integer

        ' Constructor without parameters.
        Public Sub New()
            mRow = 0 : mColumn = 0
            mM = 0 : mN = 0
            ' 1000 milisegundos = 1 seg
            ' 100 milisegundos = 1/10 seg
            mMiliseconds = 100
        End Sub

        ' ObjectNPC.CreateMatrix(19, 19)
        ' r = 19; c = 19;
        Public Sub CreateMatrix(r As Integer, c As Integer)
            mMatrix = New Integer(r - 1, c - 1) {}
            mM = r : mN = c
        End Sub

        ' ObjectNPC.InitializeMatrix(mMatrix)
        ' a = mMatrix;
        Public Sub InitializeMatrix(a As Integer(,))
            Dim i, j As Integer

            For i = 0 To mM - 1
                For j = 0 To mN - 1
                    mMatrix(i, j) = a(i, j)
                Next
            Next
        End Sub

        ' ObjectNPC.InitializeRoad()
        Public Sub InitializeRoad()
            mRow = 0 : mColumn = 0
        End Sub

        ' ObjectNPC.LocalizeStart()
        ' mRow = 1; mColumn = 2;
        Public Sub LocalizeStart()
            Dim i, j As Integer

            For i = 0 To mM - 1
                For j = 0 To mN - 1
                    If mMatrix(i, j) = 2 Then
                        mRow = i : mColumn = j
                    End If
                Next
            Next
        End Sub

        Public Sub MoveRightSide(picWalker As PictureBox)
            picWalker.Left = picWalker.Left + 25
            mColumn += 1
        End Sub

        Public Sub MoveLeftSide(picWalker As PictureBox)
            picWalker.Left = picWalker.Left - 25
            mColumn -= 1
        End Sub

        Public Sub MoveUpSide(picWalker As PictureBox)
            picWalker.Top = picWalker.Top - 25
            mRow -= 1
        End Sub

        Public Sub MoveDownSide(picWalker As PictureBox)
            picWalker.Top = picWalker.Top + 25
            mRow += 1
        End Sub

        Public Sub DetermineStartDirection()
            If mMatrix(mRow, mColumn + 1) <> 0 Then
                mDirection = Direction.Right
            End If
            If mMatrix(mRow, mColumn - 1) <> 0 Then
                mDirection = Direction.Left
            End If
            If mMatrix(mRow - 1, mColumn) <> 0 Then
                mDirection = Direction.Up
            End If
            If mMatrix(mRow + 1, mColumn) <> 0 Then
                mDirection = Direction.Down
            End If
        End Sub

        Public Sub InitializeRapidMovement(picWalker As PictureBox)
            DetermineStartDirection()

            Select Case mDirection
                Case Direction.Down
                    MoveDownSide(picWalker)
                Case Direction.Up
                    MoveUpSide(picWalker)
                Case Direction.Right
                    MoveRightSide(picWalker)
                Case Direction.Left
                    MoveLeftSide(picWalker)
            End Select
        End Sub

        ' ObjectNPC.InitializePausedMovement(txtDirection, picWalker)
        ' txtDirection = txtDirection; picWalker = picWalker;
        Public Sub InitializePausedMovement(txtDirection As TextBox,
                                            picWalker As PictureBox)
            DetermineStartDirection()

            Select Case mDirection
                Case Direction.Down
                    MoveDownSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                    txtDirection.Text = mDirection.ToString()
                Case Direction.Up
                    MoveUpSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                    txtDirection.Text = mDirection.ToString()
                Case Direction.Right
                    MoveRightSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                    txtDirection.Text = mDirection.ToString()
                Case Direction.Left
                    MoveLeftSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                    txtDirection.Text = mDirection.ToString()
            End Select
        End Sub

        Public Function DetermineFinishDirection(picWalker As PictureBox) As Boolean
            If mMatrix(mRow, mColumn + 1) = 3 Then
                mDirection = Direction.Right
                MoveRightSide(picWalker)
                Return True
            ElseIf mMatrix(mRow, mColumn - 1) = 3 Then
                mDirection = Direction.Left
                MoveLeftSide(picWalker)
                Return True
            ElseIf mMatrix(mRow - 1, mColumn) = 3 Then
                mDirection = Direction.Up
                MoveUpSide(picWalker)
                Return True
            ElseIf mMatrix(mRow + 1, mColumn) = 3 Then
                mDirection = Direction.Down
                MoveDownSide(picWalker)
                Return True
            Else
                Return False
            End If
        End Function

        ' Observers (Watchers) - Observadores (Vigilantes)
        Public Function ObserveRightSide() As Boolean
            If mMatrix(mRow, mColumn + 1) <> 0 Then
                Return True
            Else
                Return False
            End If
        End Function

        Public Function ObserveLeftSide() As Boolean
            If mMatrix(mRow, mColumn - 1) <> 0 Then
                Return True
            Else
                Return False
            End If
        End Function

        Public Function ObserveUpSide() As Boolean
            If mMatrix(mRow - 1, mColumn) <> 0 Then
                Return True
            Else
                Return False
            End If
        End Function

        Public Function ObserveDownSide() As Boolean
            If mMatrix(mRow + 1, mColumn) <> 0 Then
                Return True
            Else
                Return False
            End If
        End Function

        ' Regla de la Mano Izquierda.
        ' Prioridad: izquierda relativa, frente, derecha relativa, giro de 180°.
        Public Sub RapidMovementWithAILeft(picWalker As PictureBox)
            ' Mirando a la derecha: izquierda relativa = Up, derecha relativa = Down.
            If mDirection = Direction.Right Then
                If ObserveDownSide() = False AndAlso ObserveUpSide() = False AndAlso ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    MoveRightSide(picWalker)
                ElseIf ObserveDownSide() = True AndAlso ObserveUpSide() = False AndAlso ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    MoveRightSide(picWalker)
                ElseIf ObserveUpSide() = True Then
                    mDirection = Direction.Up
                    MoveUpSide(picWalker)
                ElseIf ObserveDownSide() = True AndAlso ObserveUpSide() = False AndAlso ObserveRightSide() = False Then
                    mDirection = Direction.Down
                    MoveDownSide(picWalker)
                ElseIf ObserveDownSide() = False AndAlso ObserveUpSide() = False AndAlso ObserveRightSide() = False Then
                    mDirection = Direction.Left
                    MoveLeftSide(picWalker)
                End If
            End If

            ' Mirando a la izquierda: izquierda relativa = Down, derecha relativa = Up.
            If mDirection = Direction.Left Then
                If ObserveDownSide() = False AndAlso ObserveUpSide() = False AndAlso ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    MoveLeftSide(picWalker)
                ElseIf ObserveDownSide() = False AndAlso ObserveUpSide() = True AndAlso ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    MoveLeftSide(picWalker)
                ElseIf ObserveDownSide() = True Then
                    mDirection = Direction.Down
                    MoveDownSide(picWalker)
                ElseIf ObserveDownSide() = False AndAlso ObserveUpSide() = True AndAlso ObserveLeftSide() = False Then
                    mDirection = Direction.Up
                    MoveUpSide(picWalker)
                ElseIf ObserveDownSide() = False AndAlso ObserveUpSide() = False AndAlso ObserveLeftSide() = False Then
                    mDirection = Direction.Right
                    MoveRightSide(picWalker)
                End If
            End If

            ' Mirando arriba: izquierda relativa = Left, derecha relativa = Right.
            If mDirection = Direction.Up Then
                If ObserveRightSide() = False AndAlso ObserveLeftSide() = False AndAlso ObserveUpSide() = True Then
                    mDirection = Direction.Up
                    MoveUpSide(picWalker)
                ElseIf ObserveRightSide() = True AndAlso ObserveLeftSide() = False AndAlso ObserveUpSide() = True Then
                    mDirection = Direction.Up
                    MoveUpSide(picWalker)
                ElseIf ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    MoveLeftSide(picWalker)
                ElseIf ObserveRightSide() = True AndAlso ObserveUpSide() = False AndAlso ObserveLeftSide() = False Then
                    mDirection = Direction.Right
                    MoveRightSide(picWalker)
                ElseIf ObserveUpSide() = False AndAlso ObserveLeftSide() = False AndAlso ObserveRightSide() = False Then
                    mDirection = Direction.Down
                    MoveDownSide(picWalker)
                End If
            End If

            ' Mirando abajo: izquierda relativa = Right, derecha relativa = Left.
            If mDirection = Direction.Down Then
                If ObserveRightSide() = False AndAlso ObserveLeftSide() = False AndAlso ObserveDownSide() = True Then
                    mDirection = Direction.Down
                    MoveDownSide(picWalker)
                ElseIf ObserveRightSide() = False AndAlso ObserveLeftSide() = True AndAlso ObserveDownSide() = True Then
                    mDirection = Direction.Down
                    MoveDownSide(picWalker)
                ElseIf ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    MoveRightSide(picWalker)
                ElseIf ObserveRightSide() = False AndAlso ObserveDownSide() = False AndAlso ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    MoveLeftSide(picWalker)
                ElseIf ObserveDownSide() = False AndAlso ObserveLeftSide() = False AndAlso ObserveRightSide() = False Then
                    mDirection = Direction.Up
                    MoveUpSide(picWalker)
                End If
            End If
        End Sub

        ' ObjectNPC.PausedMovementWithAILeft(txtDirection, picWalker)
        ' txtDirection = txtDirection; picWalker = picWalker;
        Public Sub PausedMovementWithAILeft(txtDirection As TextBox,
                                            picWalker As PictureBox)
            If mDirection = Direction.Right Then
                If ObserveDownSide() = False AndAlso
                   ObserveUpSide() = False AndAlso
                   ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    txtDirection.Text = mDirection.ToString()
                    MoveRightSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveDownSide() = True AndAlso
                   ObserveUpSide() = False AndAlso
                   ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    txtDirection.Text = mDirection.ToString()
                    MoveRightSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveUpSide() = True Then
                    mDirection = Direction.Up
                    txtDirection.Text = mDirection.ToString()
                    MoveUpSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveDownSide() = True AndAlso
                   ObserveUpSide() = False AndAlso
                   ObserveRightSide() = False Then
                    mDirection = Direction.Down
                    txtDirection.Text = mDirection.ToString()
                    MoveDownSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveDownSide() = False AndAlso
                   ObserveUpSide() = False AndAlso
                   ObserveRightSide() = False Then
                    mDirection = Direction.Left
                    txtDirection.Text = mDirection.ToString()
                    MoveLeftSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                End If
            End If

            If mDirection = Direction.Left Then
                If ObserveDownSide() = False AndAlso
                   ObserveUpSide() = False AndAlso
                   ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    txtDirection.Text = mDirection.ToString()
                    MoveLeftSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveDownSide() = False AndAlso
                   ObserveUpSide() = True AndAlso
                   ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    txtDirection.Text = mDirection.ToString()
                    MoveLeftSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveDownSide() = True Then
                    mDirection = Direction.Down
                    txtDirection.Text = mDirection.ToString()
                    MoveDownSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveDownSide() = False AndAlso
                   ObserveUpSide() = True AndAlso
                   ObserveLeftSide() = False Then
                    mDirection = Direction.Up
                    txtDirection.Text = mDirection.ToString()
                    MoveUpSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveDownSide() = False AndAlso
                   ObserveUpSide() = False AndAlso
                   ObserveLeftSide() = False Then
                    mDirection = Direction.Right
                    txtDirection.Text = mDirection.ToString()
                    MoveRightSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                End If
            End If

            If mDirection = Direction.Up Then
                If ObserveRightSide() = False AndAlso
                   ObserveLeftSide() = False AndAlso
                   ObserveUpSide() = True Then
                    mDirection = Direction.Up
                    txtDirection.Text = mDirection.ToString()
                    MoveUpSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveRightSide() = True AndAlso
                   ObserveLeftSide() = False AndAlso
                   ObserveUpSide() = True Then
                    mDirection = Direction.Up
                    txtDirection.Text = mDirection.ToString()
                    MoveUpSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    txtDirection.Text = mDirection.ToString()
                    MoveLeftSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveRightSide() = True AndAlso
                   ObserveUpSide() = False AndAlso
                   ObserveLeftSide() = False Then
                    mDirection = Direction.Right
                    txtDirection.Text = mDirection.ToString()
                    MoveRightSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveUpSide() = False AndAlso
                   ObserveLeftSide() = False AndAlso
                   ObserveRightSide() = False Then
                    mDirection = Direction.Down
                    txtDirection.Text = mDirection.ToString()
                    MoveDownSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                End If
            End If

            If mDirection = Direction.Down Then
                If ObserveRightSide() = False AndAlso
                   ObserveLeftSide() = False AndAlso
                   ObserveDownSide() = True Then
                    mDirection = Direction.Down
                    txtDirection.Text = mDirection.ToString()
                    MoveDownSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveRightSide() = False AndAlso
                   ObserveLeftSide() = True AndAlso
                   ObserveDownSide() = True Then
                    mDirection = Direction.Down
                    txtDirection.Text = mDirection.ToString()
                    MoveDownSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    txtDirection.Text = mDirection.ToString()
                    MoveRightSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveRightSide() = False AndAlso
                   ObserveDownSide() = False AndAlso
                   ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    txtDirection.Text = mDirection.ToString()
                    MoveLeftSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveDownSide() = False AndAlso
                   ObserveLeftSide() = False AndAlso
                   ObserveRightSide() = False Then
                    mDirection = Direction.Up
                    txtDirection.Text = mDirection.ToString()
                    MoveUpSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                End If
            End If

            ''''''''''''''''''''''''
        End Sub

    End Class

End Namespace
