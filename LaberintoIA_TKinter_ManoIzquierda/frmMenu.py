# -*- coding: utf-8 -*-
"""
frmMenu.py
Menú principal - Versión Regla de la Mano Izquierda + Manual (Tkinter).
"""

import tkinter as tk

from frmBeginnerManual import frmBeginnerManual
from frmBeginnerAutomaticLeft import frmBeginnerAutomaticLeft


class frmMenu(tk.Tk):

    def __init__(self):
        tk.Tk.__init__(self)
        self.InitializeComponent()

    def InitializeComponent(self):
        self.title("Menú principal")
        self.geometry("457x215")
        self.resizable(False, False)

        # grbMenu
        self.grbMenu = tk.LabelFrame(self, text="Menú")
        self.grbMenu.place(x=14, y=10, width=427, height=195)

        # btnBeginnerManual
        self.btnBeginnerManual = tk.Button(
            self.grbMenu,
            text="Laberinto Nivel Principiante Manual",
            command=self.btnBeginnerManual_Click)
        self.btnBeginnerManual.place(x=8, y=6, width=404, height=45)

        # btnBeginnerAutomaticLeft
        self.btnBeginnerAutomaticLeft = tk.Button(
            self.grbMenu,
            text="Laberinto Nivel Principiante Automático (Regla de la Mano Izquierda)",
            command=self.btnBeginnerAutomaticLeft_Click)
        self.btnBeginnerAutomaticLeft.place(x=8, y=57, width=404, height=51)

        # btnExit
        self.btnExit = tk.Button(self.grbMenu, text="Salir",
                                 command=self.btnExit_Click)
        self.btnExit.place(x=8, y=114, width=404, height=45)

    def btnBeginnerManual_Click(self):
        ObjForm = frmBeginnerManual(self)
        ObjForm.focus_force()

    def btnBeginnerAutomaticLeft_Click(self):
        ObjForm = frmBeginnerAutomaticLeft(self)
        ObjForm.focus_set()

    def btnExit_Click(self):
        self.destroy()
