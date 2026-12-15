import os
import tkinter as tk
from tkinter import messagebox


RESOURCES_DIR = os.path.join(os.path.dirname(os.path.abspath(__file__)), "Resources")


class Keys:
    Right = "Right"
    Left = "Left"
    Up = "Up"
    Down = "Down"


class KeyEventArgs:
    def __init__(self, keyCode):
        self.KeyCode = keyCode


class Choices:
    def __init__(self):
        self.mItems = []

    def Add(self, items):
        self.mItems.extend(items)


class GrammarBuilder:
    def __init__(self, choices):
        self.Choices = choices


class Grammar:
    def __init__(self, builder):
        self.Builder = builder


class SpeechResult:
    def __init__(self, text):
        self.Text = text


class SpeechRecognizedEventArgs:
    def __init__(self, text):
        self.Result = SpeechResult(text)


class MessageBox:
    @staticmethod
    def Show(message, title=""):
        messagebox.showinfo(title, message)


class MazeCanvas(tk.Canvas):
    """Renderiza dinamicamente la matriz 19 x 19 en 475 x 475 px (25 px/celda)."""

    def __init__(self, master, x=141, y=17, width=475, height=475, cell_size=25):
        super().__init__(
            master,
            width=width,
            height=height,
            bg="#1E293B",
            borderwidth=0,
            highlightthickness=0,
        )
        self._cell_size = cell_size
        self.place(x=x, y=y, width=width, height=height)

    def DrawMaze(self, mMatrix):
        self.delete("all")
        rows = len(mMatrix)
        cols = len(mMatrix[0]) if rows > 0 else 0
        cs = self._cell_size

        for i in range(rows):
            for j in range(cols):
                val = mMatrix[i][j]
                x0 = j * cs
                y0 = i * cs
                x1 = x0 + cs
                y1 = y0 + cs

                if val == 0:
                    fill = "#1E293B"
                    outline = "#0F172A"
                elif val == 2:
                    fill = "#BBF7D0"
                    outline = "#86EFAC"
                elif val == 3:
                    fill = "#FDE68A"
                    outline = "#F59E0B"
                else:
                    fill = "#F8FAFC"
                    outline = "#E2E8F0"

                self.create_rectangle(x0, y0, x1, y1, fill=fill, outline=outline)


class PictureBox(tk.Label):
    def __init__(self, master, image_path=None, x=0, y=0, width=25, height=25):
        super().__init__(master, borderwidth=0, highlightthickness=0)
        self._left = x
        self._top = y
        self._width = width
        self._height = height
        self._frames = []
        self._frame_index = 0
        self._anim_after_id = None
        self.Image = None

        if image_path is not None and os.path.exists(image_path):
            self._load_image(image_path)

        self.place(x=self._left, y=self._top, width=self._width, height=self._height)

    def _load_image(self, image_path):
        if image_path.lower().endswith(".gif"):
            idx = 0
            while True:
                try:
                    frame = tk.PhotoImage(file=image_path, format=f"gif -index {idx}")
                    self._frames.append(frame)
                    idx += 1
                except tk.TclError:
                    break
            if self._frames:
                self.Image = self._frames[0]
                self.configure(image=self.Image)
                if len(self._frames) > 1:
                    self._animate_gif()
        else:
            self.Image = tk.PhotoImage(file=image_path)
            self.configure(image=self.Image)

    def _animate_gif(self):
        if not self.winfo_exists():
            return
        self._frame_index = (self._frame_index + 1) % len(self._frames)
        self.Image = self._frames[self._frame_index]
        self.configure(image=self.Image)
        self._anim_after_id = self.after(120, self._animate_gif)

    @property
    def Left(self):
        return self._left

    @Left.setter
    def Left(self, value):
        self._left = value
        self.place(x=self._left, y=self._top, width=self._width, height=self._height)

    @property
    def Top(self):
        return self._top

    @Top.setter
    def Top(self, value):
        self._top = value
        self.place(x=self._left, y=self._top, width=self._width, height=self._height)


class TextBox:
    def __init__(self, master, x=0, y=0, width=100, height=20, multiline=False, enabled=True, visible=True):
        self._multiline = multiline
        self._enabled = enabled
        self._text = ""

        if multiline:
            self.widget = tk.Text(master)
        else:
            self._var = tk.StringVar(master)
            self.widget = tk.Entry(master, textvariable=self._var)

        if not enabled:
            self.widget.configure(state="disabled")

        if visible:
            self.widget.place(x=x, y=y, width=width, height=height)

    @property
    def Text(self):
        return self._text

    @Text.setter
    def Text(self, value):
        self._text = str(value)
        if not self.widget.winfo_exists():
            return
        prev_state = self.widget.cget("state")
        if prev_state == "disabled":
            self.widget.configure(state="normal")
        if self._multiline:
            self.widget.delete("1.0", tk.END)
            self.widget.insert("1.0", self._text)
        else:
            self._var.set(self._text)
        if prev_state == "disabled":
            self.widget.configure(state="disabled")


class Timer:
    def __init__(self, master, interval=50, tick_callback=None):
        self._master = master
        self.Interval = interval
        self.Tick = tick_callback
        self._enabled = False
        self._after_id = None

    @property
    def Enabled(self):
        return self._enabled

    @Enabled.setter
    def Enabled(self, value):
        if value and not self._enabled:
            self._enabled = True
            self._schedule()
        elif not value:
            self._enabled = False
            if self._after_id is not None:
                try:
                    self._master.after_cancel(self._after_id)
                except tk.TclError:
                    pass
                self._after_id = None

    def _schedule(self):
        if self._enabled and self._master.winfo_exists():
            self._after_id = self._master.after(self.Interval, self._on_tick)

    def _on_tick(self):
        self._after_id = None
        if not self._enabled or not self._master.winfo_exists():
            return
        if self.Tick is not None:
            self.Tick(self, None)
        if self._enabled and self._master.winfo_exists():
            self._schedule()
