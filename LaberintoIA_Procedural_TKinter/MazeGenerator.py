import random


class MazeGenerator:
    """
    Generador procedural de laberintos perfectos (sin ciclos ni islas)
    mediante DFS Iterativo (Recursive Backtracker) compatible con la
    matriz 19 x 19 y la Regla de la Mano Derecha.
    """

    def __init__(self, r=19, c=19):
        self.mM = r
        self.mN = c

    def GenerateMaze(self, previous_matrix=None, seed=None):
        rng = random.Random(seed) if seed is not None else random

        while True:
            mMatrix = [[0 for j in range(self.mN)] for i in range(self.mM)]

            # Interior impar 15 x 15 (filas 2..16, columnas 2..16)
            # Mantiene intacto el borde de seguridad de ceros (filas 0,1,17,18 y cols 0,1,17,18)
            start_r, start_c = 2, 2
            mMatrix[start_r][start_c] = 1
            stack = [(start_r, start_c)]

            directions = [(-2, 0), (2, 0), (0, -2), (0, 2)]

            while stack:
                r, c = stack[-1]
                neighbors = []
                for dr, dc in directions:
                    nr = r + dr
                    nc = c + dc
                    if 2 <= nr <= self.mM - 3 and 2 <= nc <= self.mN - 3:
                        if mMatrix[nr][nc] == 0:
                            neighbors.append((nr, nc, r + dr // 2, c + dc // 2))

                if neighbors:
                    nr, nc, wr, wc = rng.choice(neighbors)
                    mMatrix[wr][wc] = 1
                    mMatrix[nr][nc] = 1
                    stack.append((nr, nc))
                else:
                    stack.pop()

            # Entrada fija (2) en (1, 2) y salida fija (3) en (17, 16)
            mMatrix[1][2] = 2
            mMatrix[17][16] = 3

            if previous_matrix is None or mMatrix != previous_matrix or seed is not None:
                return mMatrix
