Imports System
Imports System.Windows.Forms

Namespace WinAppLaberynth

    Partial Public Class frmMenu
        Inherits Form

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub frmMenu_Load(sender As Object, e As EventArgs)

        End Sub

        Private Sub btnBeginnerManual_Click(sender As Object, e As EventArgs)
            Dim ObjForm As New frmBeginnerManual()
            ObjForm.Show()
        End Sub

        Private Sub btnBeginnerAutomaticLeft_Click(sender As Object, e As EventArgs)
            Dim ObjForm As New frmBeginnerAutomaticLeft()
            ObjForm.Show()
        End Sub

        Private Sub btnExit_Click(sender As Object, e As EventArgs)
            Application.Exit()
        End Sub

    End Class

End Namespace
