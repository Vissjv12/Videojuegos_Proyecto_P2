# -*- coding: utf-8 -*-
"""
NonPlayerCharacter.py
NPC (Computer AI) - Regla de la Mano Izquierda.
Adaptación a Python/Tkinter de NonPlayerCharacter.cs (WinAppLaberynth).
"""

import time
from enum import Enum


class Direction(Enum):
    Up = 0     # 0 (Field)
    Down = 1   # 1 (Field)
    Left = 2   # 2 (Field)
    Right = 3  # 3 (Field)

    def __str__(self):
        return self.name


class NonPlayerCharacter(object):  # NPC (Computer AI)

    # Constructor without parameters.
    def __init__(self):
        # Data Members - Atributes.
        self.mMatrix = None
        self.mRow = 0
        self.mColumn = 0
        self.mM = 0
        self.mN = 0
        self.mDirection = Direction.Up
        # 1000 milisegundos = 1 seg
        # 100 milisegundos = 1/10 seg
        self.mMiliseconds = 100

    # ObjectNPC.CreateMatrix(19, 19);
    # r = 19; c = 19;
    def CreateMatrix(self, r, c):
        self.mMatrix = [[0 for j in range(c)] for i in range(r)]
        self.mM = r
        self.mN = c

    # ObjectNPC.InitializeMatrix(mMatrix);
    # a = mMatrix;
    def InitializeMatrix(self, a):
        for i in range(self.mM):
            for j in range(self.mN):
                self.mMatrix[i][j] = a[i][j]

    # ObjectNPC.InitializeRoad();
    def InitializeRoad(self):
        self.mRow = 0
        self.mColumn = 0

    # ObjectNPC.LocalizeStart();
    # mRow = 1; mColumn = 2;
    def LocalizeStart(self):
        for i in range(self.mM):
            for j in range(self.mN):
                if self.mMatrix[i][j] == 2:
                    self.mRow = i
                    self.mColumn = j

    # Actuadores (±25 px)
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

    def DetermineStartDirection(self):
        if self.mMatrix[self.mRow][self.mColumn + 1] != 0:
            self.mDirection = Direction.Right
        if self.mMatrix[self.mRow][self.mColumn - 1] != 0:
            self.mDirection = Direction.Left
        if self.mMatrix[self.mRow - 1][self.mColumn] != 0:
            self.mDirection = Direction.Up
        if self.mMatrix[self.mRow + 1][self.mColumn] != 0:
            self.mDirection = Direction.Down

    def InitializeRapidMovement(self, picWalker):
        self.DetermineStartDirection()

        if self.mDirection == Direction.Down:
            self.MoveDownSide(picWalker)
        elif self.mDirection == Direction.Up:
            self.MoveUpSide(picWalker)
        elif self.mDirection == Direction.Right:
            self.MoveRightSide(picWalker)
        elif self.mDirection == Direction.Left:
            self.MoveLeftSide(picWalker)

    # ObjectNPC.InitializePausedMovement(txtDirection, picWalker);
    def InitializePausedMovement(self, txtDirection, picWalker):
        self.DetermineStartDirection()

        if self.mDirection == Direction.Down:
            self.MoveDownSide(picWalker)
        elif self.mDirection == Direction.Up:
            self.MoveUpSide(picWalker)
        elif self.mDirection == Direction.Right:
            self.MoveRightSide(picWalker)
        elif self.mDirection == Direction.Left:
            self.MoveLeftSide(picWalker)
        time.sleep(self.mMiliseconds / 1000.0)
        txtDirection.Text = str(self.mDirection)

    def DetermineFinishDirection(self, picWalker):
        if self.mMatrix[self.mRow][self.mColumn + 1] == 3:
            self.mDirection = Direction.Right
            self.MoveRightSide(picWalker)
            return True
        elif self.mMatrix[self.mRow][self.mColumn - 1] == 3:
            self.mDirection = Direction.Left
            self.MoveLeftSide(picWalker)
            return True
        elif self.mMatrix[self.mRow - 1][self.mColumn] == 3:
            self.mDirection = Direction.Up
            self.MoveUpSide(picWalker)
            return True
        elif self.mMatrix[self.mRow + 1][self.mColumn] == 3:
            self.mDirection = Direction.Down
            self.MoveDownSide(picWalker)
            return True
        else:
            return False

    # Observers (Watchers) - Observadores (Vigilantes)
    def ObserveRightSide(self):
        if self.mMatrix[self.mRow][self.mColumn + 1] != 0:
            return True
        else:
            return False

    def ObserveLeftSide(self):
        if self.mMatrix[self.mRow][self.mColumn - 1] != 0:
            return True
        else:
            return False

    def ObserveUpSide(self):
        if self.mMatrix[self.mRow - 1][self.mColumn] != 0:
            return True
        else:
            return False

    def ObserveDownSide(self):
        if self.mMatrix[self.mRow + 1][self.mColumn] != 0:
            return True
        else:
            return False

    # Regla de la Mano Izquierda.
    # Prioridad: izquierda relativa, frente, derecha relativa, giro de 180°.
    def RapidMovementWithAILeft(self, picWalker):
        # Mirando a la derecha: izquierda relativa = Up, derecha relativa = Down.
        if self.mDirection == Direction.Right:
            if self.ObserveDownSide() == False and self.ObserveUpSide() == False and self.ObserveRightSide() == True:
                self.mDirection = Direction.Right
                self.MoveRightSide(picWalker)
            elif self.ObserveDownSide() == True and self.ObserveUpSide() == False and self.ObserveRightSide() == True:
                self.mDirection = Direction.Right
                self.MoveRightSide(picWalker)
            elif self.ObserveUpSide() == True:
                self.mDirection = Direction.Up
                self.MoveUpSide(picWalker)
            elif self.ObserveDownSide() == True and self.ObserveUpSide() == False and self.ObserveRightSide() == False:
                self.mDirection = Direction.Down
                self.MoveDownSide(picWalker)
            elif self.ObserveDownSide() == False and self.ObserveUpSide() == False and self.ObserveRightSide() == False:
                self.mDirection = Direction.Left
                self.MoveLeftSide(picWalker)

        # Mirando a la izquierda: izquierda relativa = Down, derecha relativa = Up.
        if self.mDirection == Direction.Left:
            if self.ObserveDownSide() == False and self.ObserveUpSide() == False and self.ObserveLeftSide() == True:
                self.mDirection = Direction.Left
                self.MoveLeftSide(picWalker)
            elif self.ObserveDownSide() == False and self.ObserveUpSide() == True and self.ObserveLeftSide() == True:
                self.mDirection = Direction.Left
                self.MoveLeftSide(picWalker)
            elif self.ObserveDownSide() == True:
                self.mDirection = Direction.Down
                self.MoveDownSide(picWalker)
            elif self.ObserveDownSide() == False and self.ObserveUpSide() == True and self.ObserveLeftSide() == False:
                self.mDirection = Direction.Up
                self.MoveUpSide(picWalker)
            elif self.ObserveDownSide() == False and self.ObserveUpSide() == False and self.ObserveLeftSide() == False:
                self.mDirection = Direction.Right
                self.MoveRightSide(picWalker)

        # Mirando arriba: izquierda relativa = Left, derecha relativa = Right.
        if self.mDirection == Direction.Up:
            if self.ObserveRightSide() == False and self.ObserveLeftSide() == False and self.ObserveUpSide() == True:
                self.mDirection = Direction.Up
                self.MoveUpSide(picWalker)
            elif self.ObserveRightSide() == True and self.ObserveLeftSide() == False and self.ObserveUpSide() == True:
                self.mDirection = Direction.Up
                self.MoveUpSide(picWalker)
            elif self.ObserveLeftSide() == True:
                self.mDirection = Direction.Left
                self.MoveLeftSide(picWalker)
            elif self.ObserveRightSide() == True and self.ObserveUpSide() == False and self.ObserveLeftSide() == False:
                self.mDirection = Direction.Right
                self.MoveRightSide(picWalker)
            elif self.ObserveUpSide() == False and self.ObserveLeftSide() == False and self.ObserveRightSide() == False:
                self.mDirection = Direction.Down
                self.MoveDownSide(picWalker)

        # Mirando abajo: izquierda relativa = Right, derecha relativa = Left.
        if self.mDirection == Direction.Down:
            if self.ObserveRightSide() == False and self.ObserveLeftSide() == False and self.ObserveDownSide() == True:
                self.mDirection = Direction.Down
                self.MoveDownSide(picWalker)
            elif self.ObserveRightSide() == False and self.ObserveLeftSide() == True and self.ObserveDownSide() == True:
                self.mDirection = Direction.Down
                self.MoveDownSide(picWalker)
            elif self.ObserveRightSide() == True:
                self.mDirection = Direction.Right
                self.MoveRightSide(picWalker)
            elif self.ObserveRightSide() == False and self.ObserveDownSide() == False and self.ObserveLeftSide() == True:
                self.mDirection = Direction.Left
                self.MoveLeftSide(picWalker)
            elif self.ObserveDownSide() == False and self.ObserveLeftSide() == False and self.ObserveRightSide() == False:
                self.mDirection = Direction.Up
                self.MoveUpSide(picWalker)

    # ObjectNPC.PausedMovementWithAILeft(txtDirection, picWalker);
    def PausedMovementWithAILeft(self, txtDirection, picWalker):
        pause = self.mMiliseconds / 1000.0

        if self.mDirection == Direction.Right:
            if (self.ObserveDownSide() == False and
                    self.ObserveUpSide() == False and
                    self.ObserveRightSide() == True):
                self.mDirection = Direction.Right
                txtDirection.Text = str(self.mDirection)
                self.MoveRightSide(picWalker)
                time.sleep(pause)
            elif (self.ObserveDownSide() == True and
                    self.ObserveUpSide() == False and
                    self.ObserveRightSide() == True):
                self.mDirection = Direction.Right
                txtDirection.Text = str(self.mDirection)
                self.MoveRightSide(picWalker)
                time.sleep(pause)
            elif self.ObserveUpSide() == True:
                self.mDirection = Direction.Up
                txtDirection.Text = str(self.mDirection)
                self.MoveUpSide(picWalker)
                time.sleep(pause)
            elif (self.ObserveDownSide() == True and
                    self.ObserveUpSide() == False and
                    self.ObserveRightSide() == False):
                self.mDirection = Direction.Down
                txtDirection.Text = str(self.mDirection)
                self.MoveDownSide(picWalker)
                time.sleep(pause)
            elif (self.ObserveDownSide() == False and
                    self.ObserveUpSide() == False and
                    self.ObserveRightSide() == False):
                self.mDirection = Direction.Left
                txtDirection.Text = str(self.mDirection)
                self.MoveLeftSide(picWalker)
                time.sleep(pause)

        if self.mDirection == Direction.Left:
            if (self.ObserveDownSide() == False and
                    self.ObserveUpSide() == False and
                    self.ObserveLeftSide() == True):
                self.mDirection = Direction.Left
                txtDirection.Text = str(self.mDirection)
                self.MoveLeftSide(picWalker)
                time.sleep(pause)
            elif (self.ObserveDownSide() == False and
                    self.ObserveUpSide() == True and
                    self.ObserveLeftSide() == True):
                self.mDirection = Direction.Left
                txtDirection.Text = str(self.mDirection)
                self.MoveLeftSide(picWalker)
                time.sleep(pause)
            elif self.ObserveDownSide() == True:
                self.mDirection = Direction.Down
                txtDirection.Text = str(self.mDirection)
                self.MoveDownSide(picWalker)
                time.sleep(pause)
            elif (self.ObserveDownSide() == False and
                    self.ObserveUpSide() == True and
                    self.ObserveLeftSide() == False):
                self.mDirection = Direction.Up
                txtDirection.Text = str(self.mDirection)
                self.MoveUpSide(picWalker)
                time.sleep(pause)
            elif (self.ObserveDownSide() == False and
                    self.ObserveUpSide() == False and
                    self.ObserveLeftSide() == False):
                self.mDirection = Direction.Right
                txtDirection.Text = str(self.mDirection)
                self.MoveRightSide(picWalker)
                time.sleep(pause)

        if self.mDirection == Direction.Up:
            if (self.ObserveRightSide() == False and
                    self.ObserveLeftSide() == False and
                    self.ObserveUpSide() == True):
                self.mDirection = Direction.Up
                txtDirection.Text = str(self.mDirection)
                self.MoveUpSide(picWalker)
                time.sleep(pause)
            elif (self.ObserveRightSide() == True and
                    self.ObserveLeftSide() == False and
                    self.ObserveUpSide() == True):
                self.mDirection = Direction.Up
                txtDirection.Text = str(self.mDirection)
                self.MoveUpSide(picWalker)
                time.sleep(pause)
            elif self.ObserveLeftSide() == True:
                self.mDirection = Direction.Left
                txtDirection.Text = str(self.mDirection)
                self.MoveLeftSide(picWalker)
                time.sleep(pause)
            elif (self.ObserveRightSide() == True and
                    self.ObserveUpSide() == False and
                    self.ObserveLeftSide() == False):
                self.mDirection = Direction.Right
                txtDirection.Text = str(self.mDirection)
                self.MoveRightSide(picWalker)
                time.sleep(pause)
            elif (self.ObserveUpSide() == False and
                    self.ObserveLeftSide() == False and
                    self.ObserveRightSide() == False):
                self.mDirection = Direction.Down
                txtDirection.Text = str(self.mDirection)
                self.MoveDownSide(picWalker)
                time.sleep(pause)

        if self.mDirection == Direction.Down:
            if (self.ObserveRightSide() == False and
                    self.ObserveLeftSide() == False and
                    self.ObserveDownSide() == True):
                self.mDirection = Direction.Down
                txtDirection.Text = str(self.mDirection)
                self.MoveDownSide(picWalker)
                time.sleep(pause)
            elif (self.ObserveRightSide() == False and
                    self.ObserveLeftSide() == True and
                    self.ObserveDownSide() == True):
                self.mDirection = Direction.Down
                txtDirection.Text = str(self.mDirection)
                self.MoveDownSide(picWalker)
                time.sleep(pause)
            elif self.ObserveRightSide() == True:
                self.mDirection = Direction.Right
                txtDirection.Text = str(self.mDirection)
                self.MoveRightSide(picWalker)
                time.sleep(pause)
            elif (self.ObserveRightSide() == False and
                    self.ObserveDownSide() == False and
                    self.ObserveLeftSide() == True):
                self.mDirection = Direction.Left
                txtDirection.Text = str(self.mDirection)
                self.MoveLeftSide(picWalker)
                time.sleep(pause)
            elif (self.ObserveDownSide() == False and
                    self.ObserveLeftSide() == False and
                    self.ObserveRightSide() == False):
                self.mDirection = Direction.Up
                txtDirection.Text = str(self.mDirection)
                self.MoveUpSide(picWalker)
                time.sleep(pause)
