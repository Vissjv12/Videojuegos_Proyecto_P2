# -*- coding: utf-8 -*-
"""
Walker.py
Control manual del personaje (teclado y comandos de voz).
Adaptación a Python/Tkinter de Walker.cs (WinAppLaberynth).
"""

from WinFormsControls import Keys, MessageBox


class Walker(object):

    def __init__(self):
        self.mMatrix = None
        self.mRow = 0
        self.mColumn = 0
        self.mM = 0
        self.mN = 0

        self.mTable = None      # Choices
        self.mElements = None   # Grammar

    @property
    def Table(self):
        return self.mTable

    @Table.setter
    def Table(self, value):
        self.mTable = value

    @property
    def Elements(self):
        return self.mElements

    @Elements.setter
    def Elements(self, value):
        self.mElements = value

    def CreateMatrix(self, r, c):
        self.mMatrix = [[0 for j in range(c)] for i in range(r)]
        self.mM = r
        self.mN = c

    def InitializeMatrix(self, a):
        for i in range(self.mM):
            for j in range(self.mN):
                self.mMatrix[i][j] = a[i][j]

    def InitializeRoad(self):
        self.mRow = 0
        self.mColumn = 0

    def LocalizeStart(self):
        for i in range(self.mM):
            for j in range(self.mN):
                if self.mMatrix[i][j] == 2:
                    self.mRow = i
                    self.mColumn = j
                    return

    def MoveRightSide(self, picWalker):
        picWalker.Left = picWalker.Left + 25
        self.mColumn += 1

    def MoveLeftSide(self, picWalker):
        picWalker.Left = picWalker.Left - 25
        self.mColumn -= 1

    def MoveUpSide(self, picWalker):
        picWalker.Top = picWalker.Top - 25
        self.mRow -= 1

    def MoveDownSide(self, picWalker):
        picWalker.Top = picWalker.Top + 25
        self.mRow += 1

    def InitializeGrammar(self):
        self.mTable = ["right",
                       "left",
                       "up",
                       "down"]
        self.mElements = set(self.mTable)

    def ControlMovesInLaberynth(self, picWalker, e):
        if self.mMatrix[self.mRow][self.mColumn] != 3:
            if e.KeyCode == Keys.Right:
                if self.mMatrix[self.mRow][self.mColumn + 1] != 0:
                    self.MoveRightSide(picWalker)
            if e.KeyCode == Keys.Left:
                if self.mMatrix[self.mRow][self.mColumn - 1] != 0:
                    self.MoveLeftSide(picWalker)
            if e.KeyCode == Keys.Up:
                if self.mMatrix[self.mRow - 1][self.mColumn] != 0:
                    self.MoveUpSide(picWalker)
            if e.KeyCode == Keys.Down:
                if self.mMatrix[self.mRow + 1][self.mColumn] != 0:
                    self.MoveDownSide(picWalker)
            if self.mMatrix[self.mRow][self.mColumn] == 3:
                MessageBox.Show("Felicitaciones, buen trabajo.",
                                "Mensaje de control")

    def ControlSpeechMoves(self, picWalker, txtData, e):
        if e.Result.Text == "right":
            if self.mMatrix[self.mRow][self.mColumn + 1] != 0:
                self.MoveRightSide(picWalker)
        elif e.Result.Text == "left":
            if self.mMatrix[self.mRow][self.mColumn - 1] != 0:
                self.MoveLeftSide(picWalker)
        elif e.Result.Text == "up":
            if self.mMatrix[self.mRow - 1][self.mColumn] != 0:
                self.MoveUpSide(picWalker)
        elif e.Result.Text == "down":
            if self.mMatrix[self.mRow + 1][self.mColumn] != 0:
                self.MoveDownSide(picWalker)
        else:
            txtData.Text = txtData.Text + " " + str(e.Result.Text)
