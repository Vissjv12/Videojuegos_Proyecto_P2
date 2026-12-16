# -*- coding: utf-8 -*-
"""
Program.py
Punto de entrada principal para la aplicación (Regla de la Mano Izquierda - Tkinter).
Equivalente a Application.Run(new frmMenu()).
"""

from frmMenu import frmMenu


def Main():
    app = frmMenu()
    app.mainloop()


if __name__ == "__main__":
    Main()
