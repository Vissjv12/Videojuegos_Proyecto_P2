Imports System
Imports System.Drawing
Imports System.Windows.Forms

Imports System.Speech.Recognition

Namespace WinAppLaberynth

    Friend Class Walker

        Private mMatrix As Integer(,)
        Private mRow, mColumn As Integer
        Private mM, mN As Integer

        Private mTable As Choices
        Private mElements As Grammar

        Public Property Table As Choices
            Get
                Return mTable
            End Get
            Set(value As Choices)
                mTable = value
            End Set
        End Property

        Public Property Elements As Grammar
            Get
                Return mElements
            End Get
            Set(value As Grammar)
                mElements = value
            End Set
        End Property

        Public Sub New()
            mRow = 0 : mColumn = 0
            mM = 0 : mN = 0
        End Sub

        Public Sub CreateMatrix(r As Integer, c As Integer)
            mMatrix = New Integer(r - 1, c - 1) {}
            mM = r : mN = c
        End Sub

        Public Sub InitializeMatrix(a As Integer(,))
            Dim i, j As Integer

            For i = 0 To mM - 1
                For j = 0 To mN - 1
                    mMatrix(i, j) = a(i, j)
                Next
            Next
        End Sub

        Public Sub InitializeRoad()
            mRow = 0 : mColumn = 0
        End Sub

        Public Sub LocalizeStart()
            Dim i, j As Integer

            For i = 0 To mM - 1
                For j = 0 To mN - 1
                    If mMatrix(i, j) = 2 Then
                        mRow = i : mColumn = j
                        Return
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

        Public Sub InitializeGrammar()
            mTable = New Choices()
            mTable.Add(New String() {"right",
                                     "left",
                                     "up",
                                     "down"})
            mElements = New Grammar(New GrammarBuilder(mTable))
        End Sub

        Public Sub ControlMovesInLaberynth(picWalker As PictureBox, e As KeyEventArgs)
            If mMatrix(mRow, mColumn) <> 3 Then
                If e.KeyCode = Keys.Right Then
                    If mMatrix(mRow, mColumn + 1) <> 0 Then
                        MoveRightSide(picWalker)
                    End If
                End If
                If e.KeyCode = Keys.Left Then
                    If mMatrix(mRow, mColumn - 1) <> 0 Then
                        MoveLeftSide(picWalker)
                    End If
                End If
                If e.KeyCode = Keys.Up Then
                    If mMatrix(mRow - 1, mColumn) <> 0 Then
                        MoveUpSide(picWalker)
                    End If
                End If
                If e.KeyCode = Keys.Down Then
                    If mMatrix(mRow + 1, mColumn) <> 0 Then
                        MoveDownSide(picWalker)
                    End If
                End If
                If mMatrix(mRow, mColumn) = 3 Then
                    MessageBox.Show("Felicitaciones, buen trabajo.",
                                    "Mensaje de control")
                End If
            End If
        End Sub

        Public Sub ControlSpeechMoves(picWalker As PictureBox,
                                      txtData As TextBox,
                                      e As SpeechRecognizedEventArgs)
            If e.Result.Text = "right" Then
                If mMatrix(mRow, mColumn + 1) <> 0 Then
                    MoveRightSide(picWalker)
                End If
            ElseIf e.Result.Text = "left" Then
                If mMatrix(mRow, mColumn - 1) <> 0 Then
                    MoveLeftSide(picWalker)
                End If
            ElseIf e.Result.Text = "up" Then
                If mMatrix(mRow - 1, mColumn) <> 0 Then
                    MoveUpSide(picWalker)
                End If
            ElseIf e.Result.Text = "down" Then
                If mMatrix(mRow + 1, mColumn) <> 0 Then
                    MoveDownSide(picWalker)
                End If
            Else
                txtData.Text = txtData.Text & " " & e.Result.Text.ToString()
            End If
        End Sub

    End Class

End Namespace
