Imports System
Imports System.Collections.Generic
Imports System.Linq
Imports System.Text
Imports System.Threading.Tasks

Imports System.Windows.Forms
Imports System.Drawing
Imports System.Timers
Imports System.Threading

Namespace WinAppLaberynth
    Public Enum Direction
        Up      ' 0 (Field)
        Down    ' 1 (Field)
        Left    ' 2 (Field)
        Right   ' 3 (Field)
    End Enum

    Friend Class NonPlayerCharacter ' NPC (Computer AI)
        ' Data Members - Atributes.
        Private mMatrix(,) As Integer
        Private mRow As Integer, mColumn As Integer
        Private mM As Integer, mN As Integer

        Private mDirection As Direction
        Private mMiliseconds As Integer

        ' Constructor without parameters.
        Public Sub New()
            mRow = 0
            mColumn = 0
            mM = 0
            mN = 0
            ' 1000 milisegundos = 1 seg
            ' 100 milisegundos = 1/10 seg
            mMiliseconds = 100
        End Sub

        ' ObjectNPC.CreateMatrix(19, 19);
        ' r = 19; c = 19;
        Public Sub CreateMatrix(ByVal r As Integer, ByVal c As Integer)
            mMatrix = New Integer(r - 1, c - 1) {}
            mM = r
            mN = c
        End Sub

        ' ObjectNPC.InitializeMatrix(mMatrix);
        ' a = mMatrix;
        Public Sub InitializeMatrix(ByVal a(,) As Integer)
            Dim i As Integer, j As Integer

            For i = 0 To mM - 1
                For j = 0 To mN - 1
                    mMatrix(i, j) = a(i, j)
                Next
            Next
        End Sub

        ' ObjectWalker.InitializeRoad();
        Public Sub InitializeRoad()
            mRow = 0
            mColumn = 0
        End Sub

        ' ObjectNPC.LocalizeStart();
        ' mRow = 1; mColumn = 2;
        Public Sub LocalizeStart()
            Dim i As Integer, j As Integer

            For i = 0 To mM - 1
                For j = 0 To mN - 1
                    If mMatrix(i, j) = 2 Then
                        mRow = i
                        mColumn = j
                    End If
                Next
            Next
        End Sub

        Public Sub MoveRightSide(ByVal picWalker As PictureBox)
            picWalker.Left = picWalker.Left + 25
            mColumn += 1
        End Sub

        Public Sub MoveLeftSide(ByVal picWalker As PictureBox)
            picWalker.Left = picWalker.Left - 25
            mColumn -= 1
        End Sub

        Public Sub MoveUpSide(ByVal picWalker As PictureBox)
            picWalker.Top = picWalker.Top - 25
            mRow -= 1
        End Sub

        Public Sub MoveDownSide(ByVal picWalker As PictureBox)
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

        Public Sub InitializeRapidMovement(ByVal picWalker As PictureBox)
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

        ' ObjectNPC.InitializePausedMovement(txtDirection, picWalker);
        ' txtDirection = txtDirection; picWalker = picWalker;
        Public Sub InitializePausedMovement(ByVal txtDirection As TextBox,
                                            ByVal picWalker As PictureBox)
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

        Public Function DetermineFinishDirection(ByVal picWalker As PictureBox) As Boolean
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

        Public Sub RapidMovementWithAI(ByVal picWalker As PictureBox)
            If mDirection = Direction.Right Then
                If ObserveUpSide() = False AndAlso ObserveDownSide() = False AndAlso ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    MoveRightSide(picWalker)
                ElseIf ObserveUpSide() = True AndAlso ObserveDownSide() = False AndAlso ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    MoveRightSide(picWalker)
                ElseIf ObserveDownSide() = True Then
                    mDirection = Direction.Down
                    MoveDownSide(picWalker)
                ElseIf ObserveUpSide() = True AndAlso ObserveDownSide() = False AndAlso ObserveRightSide() = False Then
                    mDirection = Direction.Up
                    MoveUpSide(picWalker)
                ElseIf ObserveUpSide() = False AndAlso ObserveDownSide() = False AndAlso ObserveRightSide() = False Then
                    mDirection = Direction.Left
                    MoveLeftSide(picWalker)
                End If
            End If

            If mDirection = Direction.Left Then
                If ObserveUpSide() = False AndAlso ObserveDownSide() = False AndAlso ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    MoveLeftSide(picWalker)
                ElseIf ObserveUpSide() = False AndAlso ObserveDownSide() = True AndAlso ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    MoveLeftSide(picWalker)
                ElseIf ObserveUpSide() = True Then
                    mDirection = Direction.Up
                    MoveUpSide(picWalker)
                ElseIf ObserveUpSide() = False AndAlso ObserveDownSide() = True AndAlso ObserveLeftSide() = False Then
                    mDirection = Direction.Down
                    MoveDownSide(picWalker)
                ElseIf ObserveUpSide() = False AndAlso ObserveDownSide() = False AndAlso ObserveLeftSide() = False Then
                    mDirection = Direction.Right
                    MoveRightSide(picWalker)
                End If
            End If

            If mDirection = Direction.Up Then
                If ObserveLeftSide() = False AndAlso ObserveRightSide() = False AndAlso ObserveUpSide() = True Then
                    mDirection = Direction.Up
                    MoveUpSide(picWalker)
                ElseIf ObserveLeftSide() = True AndAlso ObserveRightSide() = False AndAlso ObserveUpSide() = True Then
                    mDirection = Direction.Up
                    MoveUpSide(picWalker)
                ElseIf ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    MoveRightSide(picWalker)
                ElseIf ObserveLeftSide() = True AndAlso ObserveUpSide() = False AndAlso ObserveRightSide() = False Then
                    mDirection = Direction.Left
                    MoveLeftSide(picWalker)
                ElseIf ObserveUpSide() = False AndAlso ObserveRightSide() = False AndAlso ObserveLeftSide() = False Then
                    mDirection = Direction.Down
                    MoveDownSide(picWalker)
                End If
            End If

            If mDirection = Direction.Down Then
                If ObserveLeftSide() = False AndAlso ObserveRightSide() = False AndAlso ObserveDownSide() = True Then
                    mDirection = Direction.Down
                    MoveDownSide(picWalker)
                ElseIf ObserveLeftSide() = False AndAlso ObserveRightSide() = True AndAlso ObserveDownSide() = True Then
                    mDirection = Direction.Down
                    MoveDownSide(picWalker)
                ElseIf ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    MoveLeftSide(picWalker)
                ElseIf ObserveLeftSide() = False AndAlso ObserveDownSide() = False AndAlso ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    MoveRightSide(picWalker)
                ElseIf ObserveDownSide() = False AndAlso ObserveRightSide() = False AndAlso ObserveLeftSide() = False Then
                    mDirection = Direction.Up
                    MoveUpSide(picWalker)
                End If
            End If
        End Sub

        ' ObjectNPC.PausedMovementWithAI(txtDirection, picWalker);
        ' txtDirection = txtDirection; picWalker = picWalker;
        Public Sub PausedMovementWithAI(ByVal txtDirection As TextBox,
                                        ByVal picWalker As PictureBox)
            If mDirection = Direction.Right Then
                If ObserveUpSide() = False AndAlso
                    ObserveDownSide() = False AndAlso
                    ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    txtDirection.Text = mDirection.ToString()
                    MoveRightSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveUpSide() = True AndAlso
                    ObserveDownSide() = False AndAlso
                    ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    txtDirection.Text = mDirection.ToString()
                    MoveRightSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveDownSide() = True Then
                    mDirection = Direction.Down
                    txtDirection.Text = mDirection.ToString()
                    MoveDownSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveUpSide() = True AndAlso
                    ObserveDownSide() = False AndAlso
                    ObserveRightSide() = False Then
                    mDirection = Direction.Up
                    txtDirection.Text = mDirection.ToString()
                    MoveUpSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveUpSide() = False AndAlso
                    ObserveDownSide() = False AndAlso
                    ObserveRightSide() = False Then
                    mDirection = Direction.Left
                    txtDirection.Text = mDirection.ToString()
                    MoveLeftSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                End If
            End If

            If mDirection = Direction.Left Then
                If ObserveUpSide() = False AndAlso
                    ObserveDownSide() = False AndAlso
                    ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    txtDirection.Text = mDirection.ToString()
                    MoveLeftSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveUpSide() = False AndAlso
                    ObserveDownSide() = True AndAlso
                    ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    txtDirection.Text = mDirection.ToString()
                    MoveLeftSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveUpSide() = True Then
                    mDirection = Direction.Up
                    txtDirection.Text = mDirection.ToString()
                    MoveUpSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveUpSide() = False AndAlso
                    ObserveDownSide() = True AndAlso
                    ObserveLeftSide() = False Then
                    mDirection = Direction.Down
                    txtDirection.Text = mDirection.ToString()
                    MoveDownSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveUpSide() = False AndAlso
                    ObserveDownSide() = False AndAlso
                    ObserveLeftSide() = False Then
                    mDirection = Direction.Right
                    txtDirection.Text = mDirection.ToString()
                    MoveRightSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                End If
            End If

            If mDirection = Direction.Up Then
                If ObserveLeftSide() = False AndAlso
                    ObserveRightSide() = False AndAlso
                    ObserveUpSide() = True Then
                    mDirection = Direction.Up
                    txtDirection.Text = mDirection.ToString()
                    MoveUpSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveLeftSide() = True AndAlso
                    ObserveRightSide() = False AndAlso
                    ObserveUpSide() = True Then
                    mDirection = Direction.Up
                    txtDirection.Text = mDirection.ToString()
                    MoveUpSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    txtDirection.Text = mDirection.ToString()
                    MoveRightSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveLeftSide() = True AndAlso
                    ObserveUpSide() = False AndAlso
                    ObserveRightSide() = False Then
                    mDirection = Direction.Left
                    txtDirection.Text = mDirection.ToString()
                    MoveLeftSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveUpSide() = False AndAlso
                    ObserveRightSide() = False AndAlso
                    ObserveLeftSide() = False Then
                    mDirection = Direction.Down
                    txtDirection.Text = mDirection.ToString()
                    MoveDownSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                End If
            End If

            If mDirection = Direction.Down Then
                If ObserveLeftSide() = False AndAlso
                    ObserveRightSide() = False AndAlso
                    ObserveDownSide() = True Then
                    mDirection = Direction.Down
                    MoveDownSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveLeftSide() = False AndAlso
                    ObserveRightSide() = True AndAlso
                    ObserveDownSide() = True Then
                    mDirection = Direction.Down
                    txtDirection.Text = mDirection.ToString()
                    MoveDownSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveLeftSide() = True Then
                    mDirection = Direction.Left
                    txtDirection.Text = mDirection.ToString()
                    MoveLeftSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveLeftSide() = False AndAlso
                    ObserveDownSide() = False AndAlso
                    ObserveRightSide() = True Then
                    mDirection = Direction.Right
                    txtDirection.Text = mDirection.ToString()
                    MoveRightSide(picWalker)
                    Thread.Sleep(mMiliseconds)
                ElseIf ObserveDownSide() = False AndAlso
                    ObserveRightSide() = False AndAlso
                    ObserveLeftSide() = False Then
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
