Imports System
Imports System.Windows.Forms

Module Program
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New FrmLabyrinth())
    End Sub
End Module

Public Class FrmLabyrinth
    Inherits Form
    Private ReadOnly walker As New Walker()
    Private ReadOnly board As New TableLayoutPanel()
    Private ReadOnly status As New Label()

    Public Sub New()
        Text = "Laberinto con Speech Recognition - Visual Basic"
        ClientSize = New Drawing.Size(620, 650)
        KeyPreview = True
        board.RowCount = 19 : board.ColumnCount = 19
        board.Location = New Drawing.Point(10, 10)
        board.Size = New Drawing.Size(570, 570)
        For r = 0 To 18
            board.RowStyles.Add(New RowStyle(SizeType.Percent, 100 / 19.0F))
            board.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100 / 19.0F))
            For c = 0 To 18
                Dim cell As New Panel With {.Dock = DockStyle.Fill, .Margin = New Padding(1)}
                board.Controls.Add(cell, c, r)
            Next
        Next
        status.AutoSize = True : status.Location = New Drawing.Point(10, 600)
        status.Text = "Use las flechas: Right, Left, Up, Down"
        Controls.Add(board) : Controls.Add(status)
        AddHandler KeyDown, AddressOf OnKeyDown
        DrawMaze()
    End Sub

    Private Sub DrawMaze()
        For r = 0 To 18
            For c = 0 To 18
                Dim cell = DirectCast(board.GetControlFromPosition(c, r), Panel)
                Select Case walker.mMatrix(r, c)
                    Case 0 : cell.BackColor = Drawing.Color.FromArgb(30, 30, 30)
                    Case 2 : cell.BackColor = Drawing.Color.LightGreen
                    Case 3 : cell.BackColor = Drawing.Color.Gold
                    Case Else : cell.BackColor = Drawing.Color.White
                End Select
            Next
        Next
        DirectCast(board.GetControlFromPosition(walker.mColumn, walker.mRow), Panel).BackColor = Drawing.Color.MediumPurple
    End Sub

    Private Sub OnKeyDown(sender As Object, e As KeyEventArgs)
        Dim direction = ""
        Select Case e.KeyCode
            Case Keys.Right : direction = "right"
            Case Keys.Left : direction = "left"
            Case Keys.Up : direction = "up"
            Case Keys.Down : direction = "down"
        End Select
        If direction = "" Then Return
        If walker.Move(direction) Then
            DrawMaze()
            If walker.mMatrix(walker.mRow, walker.mColumn) = 3 Then MessageBox.Show("Felicitaciones, buen trabajo.")
        End If
    End Sub
End Class
