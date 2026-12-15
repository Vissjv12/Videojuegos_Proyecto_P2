import os
import tkinter as tk

from MazeGenerator import MazeGenerator
from Walker import Walker
from WinFormsControls import (
    RESOURCES_DIR,
    KeyEventArgs,
    MazeCanvas,
    PictureBox,
    SpeechRecognizedEventArgs,
    TextBox,
)


class frmBeginnerManual(tk.Toplevel):
    START_X = 141 + 2 * 25
    START_Y = 17 + 1 * 25

    def __init__(self, master=None):
        super().__init__(master)
        self.ObjectWalker = Walker()
        self.ObjectGenerator = MazeGenerator(19, 19)

        self.mSynthesizer = None
        self.mPrompt = None
        self.mRecognition = None

        self.mMatrix = None
        self.mRound = 0

        self.InitializeComponent()
        self.frmLaberynth_Load(self, None)

    def InitializeComponent(self):
        self.title("Laberinto Procedural — Manual")
        self.geometry("637x585")
        self.resizable(False, False)

        # picLaberynth (Canvas dinamico 475 x 475)
        self.picLaberynth = MazeCanvas(
            self,
            x=141, y=17, width=475, height=475, cell_size=25
        )

        # picMouse
        self.picMouse = PictureBox(
            self,
            image_path=os.path.join(RESOURCES_DIR, "raton perez.png"),
            x=62, y=13, width=75, height=105
        )

        # picWalker
        self.picWalker = PictureBox(
            self,
            image_path=os.path.join(RESOURCES_DIR, "picWalker.gif"),
            x=self.START_X, y=self.START_Y, width=25, height=25
        )
        self.picWalker.lift()
        self.picWalker.bind("<Button-1>", self.picWalker_Click)

        # picCheese
        self.picCheese = PictureBox(
            self,
            image_path=os.path.join(RESOURCES_DIR, "ima_queso.gif"),
            x=528, y=498, width=75, height=75
        )

        # lblRound
        self.lblRound = tk.Label(self, text="Laberinto #1", font=("Segoe UI", 9, "bold"))
        self.lblRound.place(x=15, y=120, width=105, height=20)

        # btnNewMaze
        self.btnNewMaze = tk.Button(self, text="Nuevo", command=self.btnNewMaze_Click)
        self.btnNewMaze.place(x=20, y=148, width=90, height=38)

        # btnExit
        self.btnExit = tk.Button(self, text="Salir", command=self.btnExit_Click)
        self.btnExit.place(x=20, y=194, width=90, height=38)

        # txtData
        self.txtData = TextBox(
            self,
            x=717, y=119, width=236, height=214,
            multiline=True, enabled=False
        )

        self.bind("<KeyPress>", self.frmLaberynth_KeyDown)
        self.focus_force()

    def GenerateNewMaze(self, seed=None):
        self.mMatrix = self.ObjectGenerator.GenerateMaze(previous_matrix=self.mMatrix, seed=seed)
        self.mRound += 1

        self.ObjectWalker.CreateMatrix(19, 19)
        self.ObjectWalker.InitializeMatrix(self.mMatrix)
        self.ObjectWalker.InitializeRoad()
        self.ObjectWalker.LocalizeStart()

        self.picLaberynth.DrawMaze(self.mMatrix)
        self.picWalker.Left = self.START_X
        self.picWalker.Top = self.START_Y
        self.picWalker.lift()
        self.lblRound.configure(text=f"Laberinto #{self.mRound}")
        self.focus_force()

    def StartSpeech(self):
        self.ObjectWalker.InitializeGrammar()

        try:
            import speech_recognition as sr

            self.mRecognition = sr.Recognizer()
            mic = sr.Microphone()

            def _callback(recognizer, audio):
                try:
                    text = recognizer.recognize_google(audio, language="en-US").lower().strip()
                    self.after(0, lambda t=text: self.MRecognition_SpeechRecognized(self, SpeechRecognizedEventArgs(t)))
                except Exception:
                    return

            self.mRecognition.listen_in_background(mic, _callback)
        except Exception:
            return

    def MRecognition_SpeechRecognized(self, sender, e):
        if self.ObjectWalker.ControlSpeechMoves(self.picWalker, self.txtData, e):
            self.GenerateNewMaze()

    def frmLaberynth_Load(self, sender, e):
        self.GenerateNewMaze()
        self.StartSpeech()

    def frmLaberynth_KeyDown(self, event):
        e = KeyEventArgs(event.keysym)
        if self.ObjectWalker.ControlMovesInLaberynth(self.picWalker, e):
            self.GenerateNewMaze()

    def btnNewMaze_Click(self, sender=None, e=None):
        self.GenerateNewMaze()

    def btnExit_Click(self, sender=None, e=None):
        self.destroy()

    def picWalker_Click(self, event):
        self.focus_force()
