import tkinter as tk
from tkinter import messagebox
import threading


MAZE = [
    [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],
    [0,0,2,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],
    [0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0],
    [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0],
    [0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,0,1,0,0],
    [0,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0],
    [0,0,1,1,1,1,1,0,1,1,1,1,1,1,1,1,1,0,0],
    [0,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,0],
    [0,0,1,0,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0],
    [0,0,1,0,1,0,0,0,0,0,0,0,0,0,0,0,0,0,0],
    [0,0,1,0,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0],
    [0,0,1,0,0,0,0,0,0,0,0,1,0,0,0,0,0,0,0],
    [0,0,1,0,1,1,1,1,1,1,0,1,1,1,1,1,1,0,0],
    [0,0,1,0,0,0,0,0,0,1,0,0,0,0,1,0,0,0,0],
    [0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0],
    [0,0,1,0,0,0,0,0,0,1,0,0,0,0,0,0,1,0,0],
    [0,0,1,0,1,1,1,1,1,1,0,1,1,1,1,1,1,0,0],
    [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,3,0,0],
    [0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0],
]


class Walker:
    def __init__(self, maze):
        self.mMatrix = maze
        self.mM = len(maze)
        self.mN = len(maze[0])
        self.mRow, self.mColumn = self.LocalizeStart()

    def LocalizeStart(self):
        for row in range(self.mM):
            for column in range(self.mN):
                if self.mMatrix[row][column] == 2:
                    return row, column
        raise ValueError("No se encontró la entrada del laberinto")

    def move(self, direction):
        offsets = {"right": (0, 1), "left": (0, -1),
                   "up": (-1, 0), "down": (1, 0)}
        if direction not in offsets:
            return False
        dr, dc = offsets[direction]
        row, column = self.mRow + dr, self.mColumn + dc
        if not (0 <= row < self.mM and 0 <= column < self.mN):
            return False
        if self.mMatrix[row][column] == 0:
            return False
        self.mRow, self.mColumn = row, column
        return True

    @property
    def finished(self):
        return self.mMatrix[self.mRow][self.mColumn] == 3


class LabyrinthApp(tk.Tk):
    CELL = 30

    def __init__(self):
        super().__init__()
        self.title("Laberinto con Speech Recognition - Tkinter")
        self.resizable(False, False)
        self.walker = Walker([row[:] for row in MAZE])
        self.canvas = tk.Canvas(self, width=19*self.CELL, height=19*self.CELL,
                                bg="#202020", highlightthickness=0)
        self.canvas.pack(padx=12, pady=12)
        self.status = tk.StringVar(value="Use las flechas o diga: right, left, up, down")
        tk.Label(self, textvariable=self.status).pack(pady=(0, 8))
        self.bind("<KeyPress>", self.on_key)
        self.focus_force()
        self.draw()
        self.start_speech()

    def draw(self):
        self.canvas.delete("all")
        for r, row in enumerate(self.walker.mMatrix):
            for c, value in enumerate(row):
                colors = {0: "#171717", 1: "#f4f4f4", 2: "#b9f6ca", 3: "#ffe082"}
                self.canvas.create_rectangle(c*self.CELL, r*self.CELL,
                    (c+1)*self.CELL, (r+1)*self.CELL, fill=colors[value], outline="#888")
        r, c = self.walker.mRow, self.walker.mColumn
        self.canvas.create_oval(c*self.CELL+5, r*self.CELL+5,
                                (c+1)*self.CELL-5, (r+1)*self.CELL-5,
                                fill="#8e44ad", outline="#4a235a", width=2)

    def command(self, direction):
        if self.walker.move(direction):
            self.status.set(f"Movimiento: {direction}")
            self.draw()
            if self.walker.finished:
                messagebox.showinfo("Mensaje de control", "Felicitaciones, buen trabajo.")
        else:
            self.status.set("Movimiento bloqueado: hay una pared")

    def on_key(self, event):
        names = {"Right": "right", "Left": "left", "Up": "up", "Down": "down"}
        if event.keysym in names:
            self.command(names[event.keysym])

    def start_speech(self):
        try:
            import speech_recognition as sr
            import sounddevice as sd
            import numpy as np
            recognizer = sr.Recognizer()
            self.status.set("Escuchando: diga right/left/up/down o derecha/izquierda/arriba/abajo")
            def listen_loop():
                try:
                    sample_rate = 16000
                    while self.winfo_exists():
                        self.after(0, lambda: self.status.set("Escuchando..."))
                        recording = sd.rec(int(3 * sample_rate), samplerate=sample_rate,
                                          channels=1, dtype="float32")
                        sd.wait()
                        audio_bytes = np.int16(np.clip(recording[:, 0], -1, 1) * 32767).tobytes()
                        audio = sr.AudioData(audio_bytes, sample_rate, 2)
                        self.after(0, lambda: self.status.set("Audio recibido; interpretando..."))
                        try:
                            text = recognizer.recognize_google(audio, language="es-ES").lower().strip()
                        except sr.UnknownValueError:
                            self.after(0, lambda: self.status.set("No entendí la voz; repita el comando"))
                            continue
                        except sr.RequestError:
                            self.after(0, lambda: self.status.set("No hay conexión con Google Speech"))
                            continue
                        commands = {
                            "right": "right", "derecha": "right",
                            "left": "left", "izquierda": "left",
                            "up": "up", "arriba": "up",
                            "down": "down", "abajo": "down",
                        }
                        command = commands.get(text)
                        self.after(0, lambda t=text: self.status.set(f"Detectado: {t}"))
                        if command:
                            self.after(0, lambda c=command: self.command(c))
                except Exception as error:
                    self.after(0, lambda: self.status.set(f"Error de audio: {error}"))
            self._speech_thread = threading.Thread(target=listen_loop, daemon=True)
            self._speech_thread.start()
        except Exception as error:
            self._speech_thread = None
            self.status.set(f"Micrófono no disponible: {error}")


if __name__ == "__main__":
    LabyrinthApp().mainloop()
