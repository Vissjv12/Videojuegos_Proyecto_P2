Imports System
Imports System.Windows.Forms

Namespace WinAppLaberynth

    Partial Public Class frmBeginnerAutomaticLeft
        Inherits Form

        Private ObjectNPC As New NonPlayerCharacter()
        Private mMatrix As Integer(,) = New Integer(,) {
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, ' fil = 0; col = 0;
            {0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, ' fil = 1; col = 2;
            {0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0},
            {0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 1, 0, 0},
            {0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0},
            {0, 0, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0},
            {0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0},
            {0, 0, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0},
            {0, 0, 1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0},
            {0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 1, 0, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 0, 0},
            {0, 0, 1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 0, 0, 0},
            {0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0},
            {0, 0, 1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 1, 0, 0},
            {0, 0, 1, 0, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 0, 0},
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0}, ' fil = 17; col = 16;
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}
        }

        Public Sub New()
            InitializeComponent()

            ' Carga segura de imágenes desde la carpeta Resources.
            Me.picLaberynth.Image = LoadResourceImage("Laberinto1.jpg")
            Me.picMouse.Image = LoadResourceImage("raton perez.jpg")
            Me.picCheese.Image = LoadResourceImage("ima_queso.gif")
            Me.picWalker.Image = LoadResourceImage("picWalker.gif")
            Me.picWalker.BringToFront()
        End Sub

        Private Sub frmBeginnerAutomaticLeft_Load(sender As Object, e As EventArgs)
            ObjectNPC.CreateMatrix(19, 19)
            ObjectNPC.InitializeMatrix(mMatrix)
            ObjectNPC.InitializeRoad()
        End Sub

        Private Sub btnSolve_Click(sender As Object, e As EventArgs)
            btnSolve.Enabled = False
            ObjectNPC.LocalizeStart()
            ObjectNPC.InitializeRapidMovement(picWalker)
            tmrBeginner.Enabled = True

            'ObjectNPC.LocalizeStart()

            'ObjectNPC.InitializeRapidMovement(picWalker)
            'Do
            '    ObjectNPC.RapidMovementWithAILeft(picWalker)
            'Loop While Not ObjectNPC.DetermineFinishDirection(picWalker)

            'ObjectNPC.InitializePausedMovement(txtDirection, picWalker)
            'Do
            '    ObjectNPC.PausedMovementWithAILeft(txtDirection, picWalker)
            'Loop While Not ObjectNPC.DetermineFinishDirection(picWalker)
        End Sub

        Private Sub btnExit_Click(sender As Object, e As EventArgs)
            tmrBeginner.Enabled = False
            Close()
        End Sub

        Private Sub tmrBeginner_Tick(sender As Object, e As EventArgs)
            ObjectNPC.RapidMovementWithAILeft(picWalker)
            If ObjectNPC.DetermineFinishDirection(picWalker) Then
                tmrBeginner.Enabled = False
                MessageBox.Show("Haz llegado al final")
            End If
        End Sub

    End Class

End Namespace
