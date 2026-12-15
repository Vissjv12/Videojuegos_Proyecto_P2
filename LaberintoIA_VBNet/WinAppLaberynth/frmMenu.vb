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
    Public Partial Class frmMenu
        Inherits Form

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub frmMenu_Load(ByVal sender As Object, ByVal e As EventArgs)

        End Sub

        Private Sub btnBeginnerManual_Click(ByVal sender As Object, ByVal e As EventArgs)
            Dim ObjForm As New frmBeginnerManual()
            ObjForm.Show()
        End Sub

        Private Sub btnBeginnerAutomatic_Click(ByVal sender As Object, ByVal e As EventArgs)
            Dim ObjForm As New frmBeginnerAutomaticRight()
            ObjForm.Show()
        End Sub

        Private Sub btnExit_Click(ByVal sender As Object, ByVal e As EventArgs)
            Application.Exit()
        End Sub
    End Class
End Namespace
