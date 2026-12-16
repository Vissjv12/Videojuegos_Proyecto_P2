Public Class Walker
    Public ReadOnly mMatrix As Integer(,)
    Public mRow As Integer
    Public mColumn As Integer

    Public Sub New()
        mMatrix = New Integer(18, 18) {
            {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
            {0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
            {0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0},
            {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0},
            {0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,0,1,0,0},
            {0,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0},
            {0,0,1,1,1,1,1,0,1,1,1,1,1,1,1,1,1,0,0},
            {0,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0},
            {0,0,1,0,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0},
            {0,0,1,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
            {0,0,1,0,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0},
            {0,0,1,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0},
            {0,0,1,0,1,1,1,1,1,1,0,1,1,1,1,1,1,0,0},
            {0,0,1,0,0,0,0,0,0,1,0,0,0,0,1,0,0,0,0},
            {0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0},
            {0,0,1,0,0,0,0,0,0,1,0,0,0,0,0,0,1,0,0},
            {0,0,1,0,1,1,1,1,1,1,0,1,1,1,1,1,1,0,0},
            {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,3,0,0},
            {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0}}
        For r = 0 To 18
            For c = 0 To 18
                If mMatrix(r, c) = 2 Then mRow = r : mColumn = c
            Next
        Next
    End Sub

    Public Function Move(direction As String) As Boolean
        Dim dr = 0, dc = 0
        Select Case direction.ToLower()
            Case "right" : dc = 1
            Case "left" : dc = -1
            Case "up" : dr = -1
            Case "down" : dr = 1
            Case Else : Return False
        End Select
        Dim nr = mRow + dr, nc = mColumn + dc
        If nr < 0 OrElse nr > 18 OrElse nc < 0 OrElse nc > 18 OrElse mMatrix(nr, nc) = 0 Then Return False
        mRow = nr : mColumn = nc
        Return True
    End Function
End Class
