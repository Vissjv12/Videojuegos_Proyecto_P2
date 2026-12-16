Imports System
Imports System.Windows.Forms

Imports System.Speech.Synthesis
Imports System.Speech.Recognition

Namespace WinAppLaberynth

    Partial Public Class frmBeginnerManual
        Inherits Form

        Private ObjectWalker As New Walker()

        Private mSynthesizer As SpeechSynthesizer
        Private mPrompt As PromptBuilder
        Private mRecognition As SpeechRecognitionEngine

        Private mMatrix As Integer(,) = New Integer(,) {
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
            {0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0},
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
            {0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0},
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

        Private Sub StartSpeech()
            ObjectWalker.InitializeGrammar()

            Try
                mSynthesizer = New SpeechSynthesizer()
                mPrompt = New PromptBuilder()
                mRecognition = New SpeechRecognitionEngine()
                mRecognition.RequestRecognizerUpdate()
                mRecognition.LoadGrammar(ObjectWalker.Elements)
                AddHandler mRecognition.SpeechRecognized, AddressOf MRecognition_SpeechRecognized
                mRecognition.SetInputToDefaultAudioDevice()
                mRecognition.RecognizeAsync(RecognizeMode.Multiple)
            Catch
                Return
            End Try
        End Sub

        Private Sub MRecognition_SpeechRecognized(sender As Object,
                                                  e As SpeechRecognizedEventArgs)
            ObjectWalker.ControlSpeechMoves(picWalker, txtData, e)
        End Sub

        Private Sub frmLaberynth_Load(sender As Object, e As EventArgs)
            ObjectWalker.CreateMatrix(19, 19)
            ObjectWalker.InitializeMatrix(mMatrix)
            ObjectWalker.InitializeRoad()
            ObjectWalker.LocalizeStart()

            StartSpeech()
        End Sub

        Private Sub frmLaberynth_KeyDown(sender As Object, e As KeyEventArgs)
            ObjectWalker.ControlMovesInLaberynth(picWalker, e)
        End Sub

        Private Sub frmLaberynth_FormClosed(sender As Object, e As FormClosedEventArgs)
            Try
                If mRecognition IsNot Nothing Then
                    mRecognition.RecognizeAsyncCancel()
                    mRecognition.Dispose()
                End If
            Catch
            End Try
        End Sub

        Private Sub picWalker_Click(sender As Object, e As EventArgs)

        End Sub

    End Class

End Namespace
