from enum import Enum
import time


class Direction(Enum):
    Up = 0      # 0 (Field)
    Down = 1    # 1 (Field)
    Left = 2    # 2 (Field)
    Right = 3   # 3 (Field)

    def __str__(self):
        return self.name


class NonPlayerCharacter:  # NPC (Computer AI)
    # Constructor without parameters.
    def __init__(self):
        # Data Members - Atributes.
        self.mMatrix = None
        self.mRow = 0
        self.mColumn = 0
        self.mM = 0
        self.mN = 0

        self.mDirection = None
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

    # ObjectWalker.InitializeRoad();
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
    # txtDirection = txtDirection; picWalker = picWalker;
    def InitializePausedMovement(self, txtDirection, picWalker):
        self.DetermineStartDirection()

        if self.mDirection == Direction.Down:
            self.MoveDownSide(picWalker)
            time.sleep(self.mMiliseconds / 1000.0)
            txtDirection.Text = str(self.mDirection)
        elif self.mDirection == Direction.Up:
            self.MoveUpSide(picWalker)
            time.sleep(self.mMiliseconds / 1000.0)
            txtDirection.Text = str(self.mDirection)
        elif self.mDirection == Direction.Right:
            self.MoveRightSide(picWalker)
            time.sleep(self.mMiliseconds / 1000.0)
            txtDirection.Text = str(self.mDirection)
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

    def RapidMovementWithAI(self, picWalker):
        if self.mDirection == Direction.Right:
            if self.ObserveUpSide() == False and self.ObserveDownSide() == False and self.ObserveRightSide() == True:
                self.mDirection = Direction.Right
                self.MoveRightSide(picWalker)
            elif self.ObserveUpSide() == True and self.ObserveDownSide() == False and self.ObserveRightSide() == True:
                self.mDirection = Direction.Right
                self.MoveRightSide(picWalker)
            elif self.ObserveDownSide() == True:
                self.mDirection = Direction.Down
                self.MoveDownSide(picWalker)
            elif self.ObserveUpSide() == True and self.ObserveDownSide() == False and self.ObserveRightSide() == False:
                self.mDirection = Direction.Up
                self.MoveUpSide(picWalker)
            elif self.ObserveUpSide() == False and self.ObserveDownSide() == False and self.ObserveRightSide() == False:
                self.mDirection = Direction.Left
                self.MoveLeftSide(picWalker)

        if self.mDirection == Direction.Left:
            if self.ObserveUpSide() == False and self.ObserveDownSide() == False and self.ObserveLeftSide() == True:
                self.mDirection = Direction.Left
                self.MoveLeftSide(picWalker)
            elif self.ObserveUpSide() == False and self.ObserveDownSide() == True and self.ObserveLeftSide() == True:
                self.mDirection = Direction.Left
                self.MoveLeftSide(picWalker)
            elif self.ObserveUpSide() == True:
                self.mDirection = Direction.Up
                self.MoveUpSide(picWalker)
            elif self.ObserveUpSide() == False and self.ObserveDownSide() == True and self.ObserveLeftSide() == False:
                self.mDirection = Direction.Down
                self.MoveDownSide(picWalker)
            elif self.ObserveUpSide() == False and self.ObserveDownSide() == False and self.ObserveLeftSide() == False:
                self.mDirection = Direction.Right
                self.MoveRightSide(picWalker)

        if self.mDirection == Direction.Up:
            if self.ObserveLeftSide() == False and self.ObserveRightSide() == False and self.ObserveUpSide() == True:
                self.mDirection = Direction.Up
                self.MoveUpSide(picWalker)
            elif self.ObserveLeftSide() == True and self.ObserveRightSide() == False and self.ObserveUpSide() == True:
                self.mDirection = Direction.Up
                self.MoveUpSide(picWalker)
            elif self.ObserveRightSide() == True:
                self.mDirection = Direction.Right
                self.MoveRightSide(picWalker)
            elif self.ObserveLeftSide() == True and self.ObserveUpSide() == False and self.ObserveRightSide() == False:
                self.mDirection = Direction.Left
                self.MoveLeftSide(picWalker)
            elif self.ObserveUpSide() == False and self.ObserveRightSide() == False and self.ObserveLeftSide() == False:
                self.mDirection = Direction.Down
                self.MoveDownSide(picWalker)

        if self.mDirection == Direction.Down:
            if self.ObserveLeftSide() == False and self.ObserveRightSide() == False and self.ObserveDownSide() == True:
                self.mDirection = Direction.Down
                self.MoveDownSide(picWalker)
            elif self.ObserveLeftSide() == False and self.ObserveRightSide() == True and self.ObserveDownSide() == True:
                self.mDirection = Direction.Down
                self.MoveDownSide(picWalker)
            elif self.ObserveLeftSide() == True:
                self.mDirection = Direction.Left
                self.MoveLeftSide(picWalker)
            elif self.ObserveLeftSide() == False and self.ObserveDownSide() == False and self.ObserveRightSide() == True:
                self.mDirection = Direction.Right
                self.MoveRightSide(picWalker)
            elif self.ObserveDownSide() == False and self.ObserveRightSide() == False and self.ObserveLeftSide() == False:
                self.mDirection = Direction.Up
                self.MoveUpSide(picWalker)

    # ObjectNPC.PausedMovementWithAI(txtDirection, picWalker);
    # txtDirection = txtDirection; picWalker = picWalker;
    def PausedMovementWithAI(self, txtDirection, picWalker):
        if self.mDirection == Direction.Right:
            if (self.ObserveUpSide() == False and
                self.ObserveDownSide() == False and
                self.ObserveRightSide() == True):
                self.mDirection = Direction.Right
                txtDirection.Text = str(self.mDirection)
                self.MoveRightSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif (self.ObserveUpSide() == True and
                self.ObserveDownSide() == False and
                self.ObserveRightSide() == True):
                self.mDirection = Direction.Right
                txtDirection.Text = str(self.mDirection)
                self.MoveRightSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif self.ObserveDownSide() == True:
                self.mDirection = Direction.Down
                txtDirection.Text = str(self.mDirection)
                self.MoveDownSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif (self.ObserveUpSide() == True and
                self.ObserveDownSide() == False and
                self.ObserveRightSide() == False):
                self.mDirection = Direction.Up
                txtDirection.Text = str(self.mDirection)
                self.MoveUpSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif (self.ObserveUpSide() == False and
                self.ObserveDownSide() == False and
                self.ObserveRightSide() == False):
                self.mDirection = Direction.Left
                txtDirection.Text = str(self.mDirection)
                self.MoveLeftSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)

        if self.mDirection == Direction.Left:
            if (self.ObserveUpSide() == False and
                self.ObserveDownSide() == False and
                self.ObserveLeftSide() == True):
                self.mDirection = Direction.Left
                txtDirection.Text = str(self.mDirection)
                self.MoveLeftSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif (self.ObserveUpSide() == False and
                self.ObserveDownSide() == True and
                self.ObserveLeftSide() == True):
                self.mDirection = Direction.Left
                txtDirection.Text = str(self.mDirection)
                self.MoveLeftSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif self.ObserveUpSide() == True:
                self.mDirection = Direction.Up
                txtDirection.Text = str(self.mDirection)
                self.MoveUpSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif (self.ObserveUpSide() == False and
                self.ObserveDownSide() == True and
                self.ObserveLeftSide() == False):
                self.mDirection = Direction.Down
                txtDirection.Text = str(self.mDirection)
                self.MoveDownSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif (self.ObserveUpSide() == False and
                self.ObserveDownSide() == False and
                self.ObserveLeftSide() == False):
                self.mDirection = Direction.Right
                txtDirection.Text = str(self.mDirection)
                self.MoveRightSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)

        if self.mDirection == Direction.Up:
            if (self.ObserveLeftSide() == False and
                self.ObserveRightSide() == False and
                self.ObserveUpSide() == True):
                self.mDirection = Direction.Up
                txtDirection.Text = str(self.mDirection)
                self.MoveUpSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif (self.ObserveLeftSide() == True and
                self.ObserveRightSide() == False and
                self.ObserveUpSide() == True):
                self.mDirection = Direction.Up
                txtDirection.Text = str(self.mDirection)
                self.MoveUpSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif self.ObserveRightSide() == True:
                self.mDirection = Direction.Right
                txtDirection.Text = str(self.mDirection)
                self.MoveRightSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif (self.ObserveLeftSide() == True and
                self.ObserveUpSide() == False and
                self.ObserveRightSide() == False):
                self.mDirection = Direction.Left
                txtDirection.Text = str(self.mDirection)
                self.MoveLeftSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif (self.ObserveUpSide() == False and
                self.ObserveRightSide() == False and
                self.ObserveLeftSide() == False):
                self.mDirection = Direction.Down
                txtDirection.Text = str(self.mDirection)
                self.MoveDownSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)

        if self.mDirection == Direction.Down:
            if (self.ObserveLeftSide() == False and
                self.ObserveRightSide() == False and
                self.ObserveDownSide() == True):
                self.mDirection = Direction.Down
                self.MoveDownSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif (self.ObserveLeftSide() == False and
                self.ObserveRightSide() == True and
                self.ObserveDownSide() == True):
                self.mDirection = Direction.Down
                txtDirection.Text = str(self.mDirection)
                self.MoveDownSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif self.ObserveLeftSide() == True:
                self.mDirection = Direction.Left
                txtDirection.Text = str(self.mDirection)
                self.MoveLeftSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif (self.ObserveLeftSide() == False and
                self.ObserveDownSide() == False and
                self.ObserveRightSide() == True):
                self.mDirection = Direction.Right
                txtDirection.Text = str(self.mDirection)
                self.MoveRightSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
            elif (self.ObserveDownSide() == False and
                self.ObserveRightSide() == False and
                self.ObserveLeftSide() == False):
                self.mDirection = Direction.Up
                txtDirection.Text = str(self.mDirection)
                self.MoveUpSide(picWalker)
                time.sleep(self.mMiliseconds / 1000.0)
