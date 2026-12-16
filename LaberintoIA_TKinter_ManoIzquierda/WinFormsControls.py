# -*- coding: utf-8 -*-
"""
WinFormsControls.py
Capa adaptadora que emula los controles de Windows Forms (PictureBox, TextBox,
Timer, MessageBox) sobre Tkinter, para que las clases del dominio
(NonPlayerCharacter) conserven las mismas llamadas que en el proyecto C#.
"""

import os
import tkinter as tk
from tkinter import messagebox

RESOURCES_DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), "Resources")


def LoadResourceImage(fileName):
    """Equivalente a Properties.Resources.<imagen>: carga PNG/GIF sin Pillow."""
    return tk.PhotoImage(file=os.path.join(RESOURCES_DIR, fileName))


class PictureBox(tk.Label):
    """Emula System.Windows.Forms.PictureBox con propiedades Left y Top."""

    def __init__(self, master, fileName, x, y, width, height, animated=False):
        tk.Label.__init__(self, master, bd=0, highlightthickness=0,
                          padx=0, pady=0)
        self._master = master
        self._x = x
        self._y = y
        self._frames = []
        self._frameIndex = 0
        if animated:
            # Animación GIF nativa de Tkinter (gif -index n).
            path = os.path.join(RESOURCES_DIR, fileName)
            index = 0
            while True:
                try:
                    frame = tk.PhotoImage(file=path,
                                          format="gif -index %d" % index)
                except tk.TclError:
                    break
                self._frames.append(frame)
                index += 1
            self.Image = self._frames[0]
        else:
            self.Image = LoadResourceImage(fileName)
        self.configure(image=self.Image)
        self.place(x=x, y=y, width=width, height=height)
        if len(self._frames) > 1:
            self._Animate()

    def _Animate(self):
        self._frameIndex = (self._frameIndex + 1) % len(self._frames)
        self.configure(image=self._frames[self._frameIndex])
        self._master.after(100, self._Animate)

    @property
    def Left(self):
        return self._x

    @Left.setter
    def Left(self, value):
        self._x = value
        self.place(x=self._x, y=self._y)

    @property
    def Top(self):
        return self._y

    @Top.setter
    def Top(self, value):
        self._y = value
        self.place(x=self._x, y=self._y)

    def BringToFront(self):
        self.lift()


class TextBox(object):
    """Emula System.Windows.Forms.TextBox (propiedad Text). Visible = False."""

    def __init__(self, master, x=0, y=0, width=100, visible=False):
        self._text = ""
        self._entry = tk.Entry(master)
        if visible:
            self._entry.place(x=x, y=y, width=width)

    @property
    def Text(self):
        return self._text

    @Text.setter
    def Text(self, value):
        self._text = value
        self._entry.delete(0, tk.END)
        self._entry.insert(0, value)


class Timer(object):
    """Emula System.Windows.Forms.Timer usando master.after() sin bloquear la UI."""

    def __init__(self, master, interval, tick):
        self._master = master
        self.Interval = interval
        self.Tick = tick
        self._enabled = False
        self._job = None

    @property
    def Enabled(self):
        return self._enabled

    @Enabled.setter
    def Enabled(self, value):
        if value and not self._enabled:
            self._enabled = True
            self._job = self._master.after(self.Interval, self._on_tick)
        elif not value and self._enabled:
            self._enabled = False
            if self._job is not None:
                self._master.after_cancel(self._job)
                self._job = None

    def _on_tick(self):
        self._job = None
        if not self._enabled:
            return
        self.Tick()
        if self._enabled:
            self._job = self._master.after(self.Interval, self._on_tick)


class MessageBox(object):
    """Emula System.Windows.Forms.MessageBox.Show."""

    @staticmethod
    def Show(text, caption=""):
        messagebox.showinfo(caption, text)


class Keys(object):
    """Emula System.Windows.Forms.Keys (teclas direccionales)."""
    Right = "Right"
    Left = "Left"
    Up = "Up"
    Down = "Down"


class KeyEventArgs(object):
    """Emula KeyEventArgs: KeyCode a partir de event.keysym de Tkinter."""

    def __init__(self, event):
        self.KeyCode = event.keysym


class SpeechRecognizedEventArgs(object):
    """Emula SpeechRecognizedEventArgs: e.Result.Text."""

    class _Result(object):
        def __init__(self, text):
            self.Text = text

    def __init__(self, text):
        self.Result = SpeechRecognizedEventArgs._Result(text)
