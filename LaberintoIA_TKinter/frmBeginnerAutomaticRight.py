import os
import tkinter as tk

from NonPlayerCharacter import NonPlayerCharacter
from WinFormsControls import (
    RESOURCES_DIR,
    MessageBox,
    PictureBox,
    TextBox,
    Timer,
)


class frmBeginnerAutomaticRight(tk.Toplevel):
    def __init__(self, master=None):
        super().__init__(master)
        self.ObjectNPC = NonPlayerCharacter()
        self.mMatrix = [
            [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0], # fil=0; col=0;
            [0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0], # fil = 1; col = 2;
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
            [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,3,0,0], # fil = 17; col = 16;
            [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0]
        ]

        self.InitializeComponent()
        self.frmBeginnerAutomatic_Load(self, None)

    def InitializeComponent(self):
        self.title("Laberinto Principiante")
        self.geometry("632x585")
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

        # picCheese
        self.picCheese = PictureBox(
            self,
            image_path=os.path.join(RESOURCES_DIR, "ima_queso.gif"),
            x=528, y=498, width=75, height=75
        )

        # txtData
        self.txtData = TextBox(
            self,
            x=691, y=132, width=236, height=214,
            multiline=True, enabled=False
        )

        # txtDirection
        self.txtDirection = TextBox(
            self,
            x=13, y=243, width=100, height=20,
            multiline=False, enabled=True, visible=False
        )

        # btnSolve
        self.btnSolve = tk.Button(self, text="Resolver", command=self.btnSolve_Click)
        self.btnSolve.place(x=20, y=132, width=90, height=42)

        # btnExit
        self.btnExit = tk.Button(self, text="Salir", command=self.btnExit_Click)
        self.btnExit.place(x=20, y=180, width=90, height=42)

        # tmrBeginner
        self.tmrBeginner = Timer(self, interval=50, tick_callback=self.tmrBeginner_Tick)

    def frmBeginnerAutomatic_Load(self, sender, e):
        self.ObjectNPC.CreateMatrix(19, 19)
        self.ObjectNPC.InitializeMatrix(self.mMatrix)
        self.ObjectNPC.InitializeRoad()

    def btnSolve_Click(self, sender=None, e=None):
        self.ObjectNPC.LocalizeStart()
        self.ObjectNPC.InitializeRapidMovement(self.picWalker)
        self.tmrBeginner.Enabled = True

        # self.ObjectNPC.LocalizeStart()
        #
        # self.ObjectNPC.InitializeRapidMovement(self.picWalker)
        # while True:
        #     self.ObjectNPC.RapidMovementWithAI(self.picWalker)
        #     if self.ObjectNPC.DetermineFinishDirection(self.picWalker):
        #         break
        #
        # self.ObjectNPC.InitializePausedMovement(self.txtDirection, self.picWalker)
        # while True:
        #     self.ObjectNPC.PausedMovementWithAI(self.txtDirection, self.picWalker)
        #     if self.ObjectNPC.DetermineFinishDirection(self.picWalker):
        #         break

    def btnExit_Click(self, sender=None, e=None):
        self.tmrBeginner.Enabled = False
        self.destroy()

    def txtDirection_TextChanged(self, sender=None, e=None):
        pass

    def tmrBeginner_Tick(self, sender, e):
        self.ObjectNPC.RapidMovementWithAI(self.picWalker)
        if self.ObjectNPC.DetermineFinishDirection(self.picWalker):
            self.tmrBeginner.Enabled = False
            MessageBox.Show("Haz llegado al final")
