# -*- coding: utf-8 -*-
"""
frmBeginnerManual.py
Laberinto Nivel Principiante Manual (teclado + reconocimiento de voz opcional).
Adaptación a Tkinter de frmBeginnerManual.cs / .Designer.cs.
"""

import tkinter as tk

from Walker import Walker
from WinFormsControls import (PictureBox, TextBox, KeyEventArgs,
                              SpeechRecognizedEventArgs)


class frmBeginnerManual(tk.Toplevel):

    def __init__(self, master=None):
        tk.Toplevel.__init__(self, master)
        self.ObjectWalker = Walker()
        self.mRecognition = None
        self._stopListening = None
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
        self.frmLaberynth_Load()

    def InitializeComponent(self):
        self.title("Laberinto Principiante")
        self.geometry("637x585")
        self.resizable(False, False)

        # txtData (fuera del área visible, igual que en el original)
        self.txtData = TextBox(self, 717, 119, 236, visible=False)
        # picLaberynth (475 x 475)
        self.picLaberynth = PictureBox(self, "Laberinto1.png", 141, 17, 475, 475)
        # picMouse
        self.picMouse = PictureBox(self, "raton perez.png", 62, 13, 75, 105)
        # picCheese
        self.picCheese = PictureBox(self, "ima_queso.gif", 528, 498, 75, 75)
        # picWalker (25 x 25) siempre en primer plano
        self.picWalker = PictureBox(self, "picWalker.gif", 192, 43, 25, 25,
                                    animated=True)
        self.picWalker.BringToFront()

        self.bind("<KeyPress>", self.frmLaberynth_KeyDown)
        self.protocol("WM_DELETE_WINDOW", self.frmLaberynth_Close)
        self.focus_force()

    def StartSpeech(self):
        self.ObjectWalker.InitializeGrammar()

        # Reconocimiento de voz opcional: requiere el paquete SpeechRecognition
        # y un micrófono. Si falta cualquiera de los dos, se ignora en silencio
        # y el juego continúa por teclado (RVOZ-10).
        try:
            import speech_recognition as sr
            self.mRecognition = sr.Recognizer()
            microphone = sr.Microphone()
            with microphone as source:
                self.mRecognition.adjust_for_ambient_noise(source, duration=0.5)
            self._stopListening = self.mRecognition.listen_in_background(
                microphone, self._OnAudio, phrase_time_limit=2)
        except Exception:
            return

    def _OnAudio(self, recognizer, audio):
        # Se ejecuta en un hilo secundario: se reenvía al hilo de Tkinter.
        try:
            text = recognizer.recognize_google(audio, language="en-US")
        except Exception:
            return
        for word in str(text).lower().split():
            if word in self.ObjectWalker.Elements:
                self.after(0, self.MRecognition_SpeechRecognized,
                           SpeechRecognizedEventArgs(word))
                return
        self.after(0, self.MRecognition_SpeechRecognized,
                   SpeechRecognizedEventArgs(str(text)))

    def MRecognition_SpeechRecognized(self, e):
        self.ObjectWalker.ControlSpeechMoves(self.picWalker, self.txtData, e)

    def frmLaberynth_Load(self):
        self.ObjectWalker.CreateMatrix(19, 19)
        self.ObjectWalker.InitializeMatrix(self.mMatrix)
        self.ObjectWalker.InitializeRoad()
        self.ObjectWalker.LocalizeStart()

        self.StartSpeech()

    def frmLaberynth_KeyDown(self, event):
        self.ObjectWalker.ControlMovesInLaberynth(self.picWalker,
                                                  KeyEventArgs(event))

    def frmLaberynth_Close(self):
        if self._stopListening is not None:
            try:
                self._stopListening(wait_for_stop=False)
            except Exception:
                pass
        self.destroy()
