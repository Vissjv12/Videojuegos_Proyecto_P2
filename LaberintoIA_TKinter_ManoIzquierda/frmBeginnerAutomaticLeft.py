# -*- coding: utf-8 -*-
"""
frmBeginnerAutomaticLeft.py
Laberinto Nivel Principiante Automático (Regla de la Mano Izquierda).
Adaptación a Tkinter de frmBeginnerAutomaticLeft.cs / .Designer.cs.
"""

import tkinter as tk

from NonPlayerCharacter import NonPlayerCharacter
from WinFormsControls import PictureBox, TextBox, Timer, MessageBox


class frmBeginnerAutomaticLeft(tk.Toplevel):

    def __init__(self, master=None):
        tk.Toplevel.__init__(self, master)
        self.ObjectNPC = NonPlayerCharacter()
        self.mMatrix = [
            [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],  # fil = 0; col = 0;
            [0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],  # fil = 1; col = 2;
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
            [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,3,0,0],  # fil = 17; col = 16;
            [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]
        ]
        self.InitializeComponent()
        self.frmBeginnerAutomaticLeft_Load()

    def InitializeComponent(self):
        self.title("Laberinto Principiante - Regla de la Mano Izquierda")
        self.geometry("632x585")
        self.resizable(False, False)

        # txtDirection (Visible = False)
        self.txtDirection = TextBox(self, 6, 242, 100, visible=False)
        # btnExit
        self.btnExit = tk.Button(self, text="Salir", command=self.btnExit_Click)
        self.btnExit.place(x=13, y=179, width=90, height=42)
        # btnSolve
        self.btnSolve = tk.Button(self, text="Resolver", command=self.btnSolve_Click)
        self.btnSolve.place(x=13, y=131, width=90, height=42)
        # picLaberynth (475 x 475)
        self.picLaberynth = PictureBox(self, "Laberinto1.png", 134, 16, 475, 475)
        # picMouse
        self.picMouse = PictureBox(self, "raton perez.png", 55, 12, 75, 105)
        # picCheese
        self.picCheese = PictureBox(self, "ima_queso.gif", 521, 497, 75, 75)
        # picWalker (25 x 25) siempre en primer plano
        self.picWalker = PictureBox(self, "picWalker.gif", 185, 42, 25, 25,
                                    animated=True)
        self.picWalker.BringToFront()
        # tmrBeginner (Interval = 50 ms)
        self.tmrBeginner = Timer(self, 50, self.tmrBeginner_Tick)

        self.protocol("WM_DELETE_WINDOW", self.btnExit_Click)

    def frmBeginnerAutomaticLeft_Load(self):
        self.ObjectNPC.CreateMatrix(19, 19)
        self.ObjectNPC.InitializeMatrix(self.mMatrix)
        self.ObjectNPC.InitializeRoad()

    def btnSolve_Click(self):
        self.btnSolve.configure(state=tk.DISABLED)
        self.ObjectNPC.LocalizeStart()
        self.ObjectNPC.InitializeRapidMovement(self.picWalker)
        self.tmrBeginner.Enabled = True

        # ObjectNPC.InitializePausedMovement(txtDirection, picWalker)
        # while not ObjectNPC.DetermineFinishDirection(picWalker):
        #     ObjectNPC.PausedMovementWithAILeft(txtDirection, picWalker)

    def btnExit_Click(self):
        self.tmrBeginner.Enabled = False
        self.destroy()

    def tmrBeginner_Tick(self):
        self.ObjectNPC.RapidMovementWithAILeft(self.picWalker)
        if self.ObjectNPC.DetermineFinishDirection(self.picWalker):
            self.tmrBeginner.Enabled = False
            MessageBox.Show("Haz llegado al final", "Regla de la Mano Izquierda")
