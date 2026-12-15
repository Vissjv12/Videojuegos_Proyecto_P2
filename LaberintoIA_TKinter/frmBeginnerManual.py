import os
import tkinter as tk

from Walker import Walker
from WinFormsControls import (
    RESOURCES_DIR,
    KeyEventArgs,
    PictureBox,
    SpeechRecognizedEventArgs,
    TextBox,
)


class frmBeginnerManual(tk.Toplevel):
    def __init__(self, master=None):
        super().__init__(master)
        self.ObjectWalker = Walker()

        self.mSynthesizer = None
        self.mPrompt = None
        self.mRecognition = None

        self.mMatrix = [
            [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],
            [0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],
            [0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0],
            [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0],
            [0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,0,1,0,0],
            [0,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0],
            [0,0,1,1,1,1,1,0,1,1,1,1,1,1,1,1,1,0,0],
            [0,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0],
            [0,0,1,0,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0],
            [0,0,1,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0],
            [0,0,1,0,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0],
            [0,0,1,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0],
            [0,0,1,0,1,1,1,1,1,1,0,1,1,1,1,1,1,0,0],
            [0,0,1,0,0,0,0,0,0,1,0,0,0,0,1,0,0,0,0],
            [0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0],
            [0,0,1,0,0,0,0,0,0,1,0,0,0,0,0,0,1,0,0],
            [0,0,1,0,1,1,1,1,1,1,0,1,1,1,1,1,1,0,0],
            [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,3,0,0],
            [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]
        ]

        self.InitializeComponent()
        self.frmLaberynth_Load(self, None)

    def InitializeComponent(self):
        self.title("Laberinto Principiante")
        self.geometry("637x585")
        self.resizable(False, False)

        # picLaberynth
        self.picLaberynth = PictureBox(
            self,
            image_path=os.path.join(RESOURCES_DIR, "Laberinto1.png"),
            x=141, y=17, width=475, height=475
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
            x=192, y=43, width=25, height=25
        )
        self.picWalker.lift()
        self.picWalker.bind("<Button-1>", self.picWalker_Click)

        # picCheese
        self.picCheese = PictureBox(
            self,
            image_path=os.path.join(RESOURCES_DIR, "ima_queso.gif"),
            x=528, y=498, width=75, height=75
        )

        # txtData
        self.txtData = TextBox(
            self,
            x=717, y=119, width=236, height=214,
            multiline=True, enabled=False
        )

        self.bind("<KeyPress>", self.frmLaberynth_KeyDown)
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
        self.ObjectWalker.ControlSpeechMoves(self.picWalker, self.txtData, e)

    def frmLaberynth_Load(self, sender, e):
        self.ObjectWalker.CreateMatrix(19, 19)
        self.ObjectWalker.InitializeMatrix(self.mMatrix)
        self.ObjectWalker.InitializeRoad()
        self.ObjectWalker.LocalizeStart()

        self.StartSpeech()

    def frmLaberynth_KeyDown(self, event):
        e = KeyEventArgs(event.keysym)
        self.ObjectWalker.ControlMovesInLaberynth(self.picWalker, e)

    def picWalker_Click(self, event):
        pass
