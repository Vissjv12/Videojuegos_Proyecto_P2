Imports System
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Data
Imports System.Drawing
Imports System.Linq
Imports System.Text
Imports System.Threading.Tasks
Imports System.Windows.Forms

Imports System.Speech.Synthesis
Imports System.Speech.Recognition
Imports System.Threading
Imports System.Diagnostics

Namespace WinAppLaberynth
    Public Partial Class frmBeginnerManual
        Inherits Form

        Private ObjectWalker As New Walker()

        Private mSynthesizer As New SpeechSynthesizer()
        Private mPrompt As New PromptBuilder()
        Private mRecognition As New SpeechRecognitionEngine()

        Private mMatrix(,) As Integer = New Integer(,) {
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
            {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0}
        }

        Public Sub New()
            InitializeComponent()
        End Sub

        Private Sub StartSpeech()
            ObjectWalker.InitializeGrammar()

            Try
                mRecognition.RequestRecognizerUpdate()
                mRecognition.LoadGrammar(ObjectWalker.Elements)
                AddHandler mRecognition.SpeechRecognized, AddressOf MRecognition_SpeechRecognized
                mRecognition.SetInputToDefaultAudioDevice()
                mRecognition.RecognizeAsync(RecognizeMode.Multiple)
            Catch
                Return
            End Try
        End Sub

        Private Sub MRecognition_SpeechRecognized(ByVal sender As Object,
                                                  ByVal e As SpeechRecognizedEventArgs)
            ObjectWalker.ControlSpeechMoves(picWalker, txtData, e)
        End Sub

        Private Sub frmLaberynth_Load(ByVal sender As Object, ByVal e As EventArgs)
            ObjectWalker.CreateMatrix(19, 19)
            ObjectWalker.InitializeMatrix(mMatrix)
            ObjectWalker.InitializeRoad()
            ObjectWalker.LocalizeStart()

            StartSpeech()
        End Sub

        Private Sub frmLaberynth_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs)
            ObjectWalker.ControlMovesInLaberynth(picWalker, e)
        End Sub

        Private Sub picWalker_Click(ByVal sender As Object, ByVal e As EventArgs)

        End Sub
    End Class
End Namespace
