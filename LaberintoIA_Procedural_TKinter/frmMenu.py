import tkinter as tk

from frmBeginnerManual import frmBeginnerManual
from frmBeginnerAutomaticRight import frmBeginnerAutomaticRight


class frmMenu(tk.Tk):
    def __init__(self):
        super().__init__()
        self.InitializeComponent()
        self.frmMenu_Load(self, None)

    def InitializeComponent(self):
        self.title("Menú principal — Laberinto Procedural")
        self.geometry("457x217")
        self.resizable(False, False)

        # grbMenu
        self.grbMenu = tk.LabelFrame(self)
        self.grbMenu.place(x=14, y=17, width=427, height=189)

        # btnBeginnerManual
        self.btnBeginnerManual = tk.Button(
            self.grbMenu,
            text="Laberinto Procedural Manual",
            command=self.btnBeginnerManual_Click
        )
        self.btnBeginnerManual.place(x=16, y=21, width=396, height=45)

        # btnBeginnerAutomatic
        self.btnBeginnerAutomatic = tk.Button(
            self.grbMenu,
            text="Laberinto Procedural Automático (Regla de la Mano Derecha)",
            command=self.btnBeginnerAutomatic_Click
        )
        self.btnBeginnerAutomatic.place(x=16, y=72, width=396, height=51)

        # btnExit
        self.btnExit = tk.Button(
            self.grbMenu,
            text="Salir",
            command=self.btnExit_Click
        )
        self.btnExit.place(x=16, y=129, width=396, height=45)

    def frmMenu_Load(self, sender, e):
        pass

    def btnBeginnerManual_Click(self, sender=None, e=None):
        ObjForm = frmBeginnerManual(self)
        ObjForm.deiconify()

    def btnBeginnerAutomatic_Click(self, sender=None, e=None):
        ObjForm = frmBeginnerAutomaticRight(self)
        ObjForm.deiconify()

    def btnExit_Click(self, sender=None, e=None):
        self.quit()
        self.destroy()
