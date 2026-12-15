Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Drawing
Imports System.Linq
Imports System.Text
Imports System.Threading.Tasks
Imports System.Windows.Forms

Namespace WinAppLaberynth
    Public Partial Class frmBeginnerAutomaticRight
        Inherits Form

        Private ObjectNPC As New NonPlayerCharacter()
        Private mMatrix(,) As Integer = New Integer(,) {
            {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0}, ' fil=0; col=0;
            {0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0}, ' fil = 1; col = 2;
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
            {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,3,0,0}, ' fil = 17; col = 16;
            {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0}
        }

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub frmBeginnerAutomatic_Load(ByVal sender As Object, ByVal e As EventArgs)
            ObjectNPC.CreateMatrix(19, 19)
            ObjectNPC.InitializeMatrix(mMatrix)
            ObjectNPC.InitializeRoad()
        End Sub

        Private Sub btnSolve_Click(ByVal sender As Object, ByVal e As EventArgs)
            ObjectNPC.LocalizeStart()
            ObjectNPC.InitializeRapidMovement(picWalker)
            tmrBeginner.Enabled = True

            'ObjectNPC.LocalizeStart()
            '
            'ObjectNPC.InitializeRapidMovement(picWalker)
            'Do
            '    ObjectNPC.RapidMovementWithAI(picWalker)
            'Loop While Not ObjectNPC.DetermineFinishDirection(picWalker)
            '
            'ObjectNPC.InitializePausedMovement(txtDirection, picWalker)
            'Do
            '    ObjectNPC.PausedMovementWithAI(txtDirection, picWalker)
            'Loop While Not ObjectNPC.DetermineFinishDirection(picWalker)
        End Sub

        Private Sub btnExit_Click(ByVal sender As Object, ByVal e As EventArgs)
            tmrBeginner.Enabled = False
            Close()
        End Sub

        Private Sub txtDirection_TextChanged(ByVal sender As Object, ByVal e As EventArgs)

        End Sub

        Private Sub tmrBeginner_Tick(ByVal sender As Object, ByVal e As EventArgs)
            ObjectNPC.RapidMovementWithAI(picWalker)
            If ObjectNPC.DetermineFinishDirection(picWalker) Then
                tmrBeginner.Enabled = False
                MessageBox.Show("Haz llegado al final")
            End If
        End Sub
    End Class
End Namespace
