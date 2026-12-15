import os
import tkinter as tk

from MazeGenerator import MazeGenerator
from NonPlayerCharacter import NonPlayerCharacter
from WinFormsControls import (
    RESOURCES_DIR,
    MazeCanvas,
    MessageBox,
    PictureBox,
    TextBox,
    Timer,
)


class frmBeginnerAutomaticRight(tk.Toplevel):
    START_X = 141 + 2 * 25
    START_Y = 17 + 1 * 25

    def __init__(self, master=None):
        super().__init__(master)
        self.ObjectNPC = NonPlayerCharacter()
        self.ObjectGenerator = MazeGenerator(19, 19)
        self.mMatrix = None
        self.mRound = 0

        self.InitializeComponent()
        self.frmBeginnerAutomatic_Load(self, None)

    def InitializeComponent(self):
        self.title("Laberinto Procedural — Mano Derecha")
        self.geometry("632x585")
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

        # picCheese
        self.picCheese = PictureBox(
            self,
            image_path=os.path.join(RESOURCES_DIR, "ima_queso.gif"),
            x=528, y=498, width=75, height=75
        )

        # lblRound
        self.lblRound = tk.Label(self, text="Laberinto #1", font=("Segoe UI", 9, "bold"))
        self.lblRound.place(x=15, y=120, width=105, height=20)

        # txtData
        self.txtData = TextBox(
            self,
            x=691, y=132, width=236, height=214,
            multiline=True, enabled=False
        )

        # txtDirection
        self.txtDirection = TextBox(
            self,
            x=13, y=290, width=100, height=20,
            multiline=False, enabled=True, visible=False
        )

        # btnSolve
        self.btnSolve = tk.Button(self, text="Resolver", command=self.btnSolve_Click)
        self.btnSolve.place(x=20, y=148, width=90, height=38)

        # btnNewMaze
        self.btnNewMaze = tk.Button(self, text="Nuevo", command=self.btnNewMaze_Click)
        self.btnNewMaze.place(x=20, y=194, width=90, height=38)

        # btnExit
        self.btnExit = tk.Button(self, text="Salir", command=self.btnExit_Click)
        self.btnExit.place(x=20, y=240, width=90, height=38)

        # tmrBeginner
        self.tmrBeginner = Timer(self, interval=50, tick_callback=self.tmrBeginner_Tick)

    def GenerateNewMaze(self, seed=None):
        self.tmrBeginner.Enabled = False
        self.mMatrix = self.ObjectGenerator.GenerateMaze(previous_matrix=self.mMatrix, seed=seed)
        self.mRound += 1

        self.ObjectNPC.CreateMatrix(19, 19)
        self.ObjectNPC.InitializeMatrix(self.mMatrix)
        self.ObjectNPC.InitializeRoad()
        self.ObjectNPC.LocalizeStart()

        self.picLaberynth.DrawMaze(self.mMatrix)
        self.picWalker.Left = self.START_X
        self.picWalker.Top = self.START_Y
        self.picWalker.lift()
        self.lblRound.configure(text=f"Laberinto #{self.mRound}")
        self.btnSolve.configure(state="normal")

    def frmBeginnerAutomatic_Load(self, sender, e):
        self.GenerateNewMaze()

    def btnSolve_Click(self, sender=None, e=None):
        self.btnSolve.configure(state="disabled")
        self.ObjectNPC.LocalizeStart()
        self.picWalker.Left = self.START_X
        self.picWalker.Top = self.START_Y
        self.ObjectNPC.InitializeRapidMovement(self.picWalker)
        self.tmrBeginner.Enabled = True

    def btnNewMaze_Click(self, sender=None, e=None):
        self.GenerateNewMaze()

    def btnExit_Click(self, sender=None, e=None):
        self.tmrBeginner.Enabled = False
        self.destroy()

    def tmrBeginner_Tick(self, sender, e):
        self.ObjectNPC.RapidMovementWithAI(self.picWalker)
        if self.ObjectNPC.DetermineFinishDirection(self.picWalker):
            self.tmrBeginner.Enabled = False
            MessageBox.Show("Haz llegado al final.\nSe generará un nuevo laberinto procedural.")
            self.GenerateNewMaze()
