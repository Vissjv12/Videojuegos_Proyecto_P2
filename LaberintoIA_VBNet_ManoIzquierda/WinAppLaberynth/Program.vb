Imports System
Imports System.Drawing
Imports System.IO
Imports System.Windows.Forms

Namespace WinAppLaberynth

    Friend Module Program

        ''' <summary>
        ''' Punto de entrada principal para la aplicación.
        ''' </summary>
        <STAThread()>
        Public Sub Main()
            Application.EnableVisualStyles()
            Application.SetCompatibleTextRenderingDefault(False)
            Application.Run(New frmMenu())
        End Sub

        ''' <summary>
        ''' Carga una imagen desde la carpeta Resources copiada junto al ejecutable
        ''' (equivalente a Properties.Resources.* del proyecto original en C#).
        ''' </summary>
        Public Function LoadResourceImage(fileName As String) As Image
            Dim path As String = System.IO.Path.Combine(Application.StartupPath, "Resources", fileName)
            Try
                Return Image.FromFile(path)
            Catch
                Return Nothing
            End Try
        End Function

    End Module

End Namespace
