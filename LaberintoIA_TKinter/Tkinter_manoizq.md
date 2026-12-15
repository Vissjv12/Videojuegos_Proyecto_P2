# Documentación Técnica — `LaberintoIA_TKinter`

Este documento registra la arquitectura, el desarrollo, las decisiones técnicas y el historial de cambios aplicados durante la migración del sistema `WinAppLaberynth` (C# Windows Forms) a **Python con Tkinter**, ubicado en la carpeta `LaberintoIA_TKinter`.

---

## 1. Objetivo y Reglas de Migración

El sistema fue portado bajo el principio de **fidelidad estructural estricta**:
- Mantener intactos el modelo matemático, la matriz `19×19`, las convenciones de nombrado (`mMatrix`, `mRow`, `mColumn`, `mM`, `mN`, `mDirection`, `mMiliseconds`, `ObjectNPC`, `ObjectWalker`, `picWalker`, `tmrBeginner`, `frm*`, `btn*`, `txt*`, `grb*`), los nombres de clases y métodos, y la estructura exacta de bifurcaciones e indentación del proyecto original en C#.
- Mantener la misma disposición visual (tamaños de ventana y coordenadas `x, y, width, height` en píxeles).
- Operar en Python Desktop (`tkinter`) sin requerir dependencias externas obligatorias.

---

## 2. Arquitectura Final del Proyecto

### 2.1 Estructura de Archivos

```text
LaberintoIA_TKinter/
├── Program.py                     # Punto de entrada (Main -> frmMenu)
├── frmMenu.py                     # Menú principal (Manual, Mano Derecha, Salir)
├── frmBeginnerManual.py           # Modo manual (teclado + voz opcional)
├── frmBeginnerAutomaticRight.py   # Modo automático (Regla de la Mano Derecha)
├── NonPlayerCharacter.py          # Clase NPC + enum Direction (IA Mano Derecha)
├── Walker.py                      # Clase Walker (control manual teclado y voz)
├── WinFormsControls.py            # Adaptadores Tkinter con interfaz WinForms
├── Tkinter_manoizq.md             # Este documento de registro arquitectónico
└── Resources/
    ├── Laberinto1.png             # Fondo del laberinto (475x475 px)
    ├── raton perez.png            # Imagen decorativa del ratón (75x105 px)
    ├── ima_queso.gif              # Imagen del queso/meta (75x75 px)
    ├── picWalker.gif              # Sprite animado del personaje (extraído de .resx)
    └── raton.png                  # Recurso auxiliar (25x25 px)
```

### 2.2 Diagrama de Dependencias

```mermaid
flowchart TD
    Program["Program.py (Main)"] --> frmMenu["frmMenu.py (tk.Tk)"]
    frmMenu -->|"btnBeginnerManual_Click"| frmManual["frmBeginnerManual.py (tk.Toplevel)"]
    frmMenu -->|"btnBeginnerAutomatic_Click"| frmAutoR["frmBeginnerAutomaticRight.py (tk.Toplevel)"]

    frmManual -->|"ObjectWalker"| Walker["Walker.py"]
    frmAutoR -->|"ObjectNPC"| NPC["NonPlayerCharacter.py"]
    frmAutoR -->|"tmrBeginner (50 ms)"| NPC

    Walker --> Controls["WinFormsControls.py"]
    NPC -->|"picWalker.Left / .Top / txtDirection.Text"| Controls
    frmManual --> Controls
    frmAutoR --> Controls
    Controls --> Resources["Resources/ (PNG y GIF nativos)"]
```

### 2.3 Correspondencia 1-a-1 con C# WinForms

| Archivo en C# (`WinAppLaberynth`) | Archivo en Python (`LaberintoIA_TKinter`) | Responsabilidad |
| :--- | :--- | :--- |
| `Program.cs` | `Program.py` | Instancia `frmMenu()` y arranca `mainloop()`. |
| `frmMenu.cs` + `.Designer.cs` | `frmMenu.py` | Ventana principal (`Menú principal`) con `grbMenu`, `btnBeginnerManual`, `btnBeginnerAutomatic` y `btnExit`. |
| `frmBeginnerManual.cs` + `.Designer.cs` | `frmBeginnerManual.py` | Ventana `637×585` con la matriz `19×19`, captura de `KeyPress` (`frmLaberynth_KeyDown`) y arranque de voz (`StartSpeech`). |
| `frmBeginnerAutomaticRight.cs` + `.Designer.cs` | `frmBeginnerAutomaticRight.py` | Ventana `632×585` con la matriz `19×19`, botones `Resolver` / `Salir` y `tmrBeginner` a `50 ms`. |
| `NonPlayerCharacter.cs` | `NonPlayerCharacter.py` | Enum `Direction`, sensores `Observe*Side`, actuadores `Move*Side`, inicialización/fin y `RapidMovementWithAI` / `PausedMovementWithAI`. |
| `Walker.cs` | `Walker.py` | Gestión de matriz, movimientos `Move*Side`, gramática de voz (`InitializeGrammar`), `ControlMovesInLaberynth` y `ControlSpeechMoves`. |
| Controles `System.Windows.Forms` | `WinFormsControls.py` | Adaptadores de compatibilidad para Tkinter. |

---

## 3. Modelo Matemático y Convenciones Conservadas

### 3.1 Representación Matricial (`mMatrix`)
- Matriz fija `19 × 19` con borde perimetral de ceros (`0`):
  - `0`: Pared / obstáculo.
  - `1`: Pasillo transitable.
  - `2`: Inicio en `(mRow = 1, mColumn = 2)`.
  - `3`: Salida / meta en `(mRow = 17, mColumn = 16)`.
- Mapeo espacial exacto:
  - Imagen `picLaberynth`: `475 × 475` px en `(141, 17)` → `25 × 25` px por celda.
  - Posición inicial de `picWalker`: `(192, 43)`, desplazándose `±25` px por cada incremento/decremento de `mColumn` o `mRow`.

### 3.2 Modelo de IA — Regla de la Mano Derecha (`NonPlayerCharacter.py`)
- **`Direction(Enum)`**: conserva exactamente el orden original (`Up = 0`, `Down = 1`, `Left = 2`, `Right = 3`).
- **Sensores**: `ObserveRightSide()`, `ObserveLeftSide()`, `ObserveUpSide()`, `ObserveDownSide()` (retornan `True` cuando la celda vecina es `!= 0`).
- **Flujo de ejecución**:
  1. `frmBeginnerAutomatic_Load`: `CreateMatrix(19, 19)` → `InitializeMatrix(mMatrix)` → `InitializeRoad()`.
  2. `btnSolve_Click`: `LocalizeStart()` → `InitializeRapidMovement(picWalker)` (determina dirección inicial y da el primer paso) → `tmrBeginner.Enabled = True`.
  3. `tmrBeginner_Tick` (cada `50 ms`): ejecuta `RapidMovementWithAI(picWalker)` y verifica `DetermineFinishDirection(picWalker)`; al detectar `3` adyacente, entra en la meta, detiene el timer y muestra `"Haz llegado al final"`.
- **Estructura de decisión preservada**: se conservaron literalmente los 4 bloques `if` por dirección (`Right`, `Left`, `Up`, `Down`) y sus 5 ramas `if/elif` internas tanto en `RapidMovementWithAI` como en `PausedMovementWithAI`, respetando el comportamiento exacto del código fuente C# (incluyendo el orden de evaluación y el conteo de 161 ticks hasta `(17, 16)`).

### 3.3 Modelo Manual (`Walker.py` + `frmBeginnerManual.py`)
- **Teclado**: `ControlMovesInLaberynth(picWalker, e)` responde a `Keys.Right`, `Keys.Left`, `Keys.Up`, `Keys.Down`, valida `!= 0` antes de mover y muestra `"Felicitaciones, buen trabajo."` al alcanzar la celda `3`.
- **Voz**: conserva `InitializeGrammar()` (`["right", "left", "up", "down"]`), `StartSpeech()` y `ControlSpeechMoves(picWalker, txtData, e)`.

---

## 4. Decisiones Técnicas de Adaptación a Python / Tkinter

1. **Capa adaptadora `WinFormsControls.py`**:
   - Se diseñó para que `NonPlayerCharacter.py` y `Walker.py` no contengan llamadas directas a Tkinter y mantengan exactamente las mismas sentencias que en C# (`picWalker.Left = picWalker.Left + 25`, `picWalker.Top = picWalker.Top - 25`, `txtDirection.Text = str(self.mDirection)`, `tmrBeginner.Enabled = True`).
   - `PictureBox(tk.Label)` expone propiedades `@property Left` y `@property Top` que invocan `place(x=..., y=...)` sin bordes (`borderwidth=0, highlightthickness=0`), evitando desfases de píxeles.
   - `PictureBox` soporta animación multi-frame nativa de GIFs mediante `tk.PhotoImage(file=..., format="gif -index i")` para `picWalker.gif` y `ima_queso.gif`.
   - `Timer` reemplaza a `System.Windows.Forms.Timer` usando `after(self.Interval, ...)` sobre el loop de eventos de Tkinter sin bloquear la interfaz.
2. **Cero dependencias externas para gráficos**:
   - En el entorno Python 3.12 disponible no estaba instalado `Pillow` (`PIL`), y `tk.PhotoImage` solo carga `PNG`/`GIF` de forma nativa.
   - Se convirtieron `Laberinto1.jpg`, `raton perez.jpg` y `raton.jpg` a `.png` mediante `System.Drawing` de .NET, se copió `ima_queso.gif` y se extrajo el sprite GIF original de `picWalker.Image` directamente desde `frmBeginnerAutomaticRight.resx` como `picWalker.gif`.
3. **Z-order y foco de teclado en Tkinter**:
   - En Tkinter los widgets creados después quedan encima; se invocó `self.picWalker.lift()` tras crear los controles para garantizar que el personaje se renderice siempre sobre `picLaberynth`.
   - En `frmBeginnerManual` se llamó `self.focus_force()` al abrir la ventana para que las teclas direccionales respondan inmediatamente.
4. **Reconocimiento de voz tolerante a fallos**:
   - `StartSpeech()` intenta importar `speech_recognition` opcionalmente dentro de `try / except Exception: return`, replicando el comportamiento silencioso del `catch { return; }` en C# si no existe micrófono o paquete de voz instalado.

---

## 5. Historial de Cambios y Decisiones Tomadas

### Fase 1 — Análisis del sistema original C#
- Se inspeccionaron todos los archivos fuente y `.Designer.cs` de `WinAppLaberynth`.
- Se confirmó que el proyecto original implementaba **Manual** y **Automático (Mano Derecha)**, mientras que `frmBeginnerAutomaticLeft.cs` era un esqueleto vacío sin evento conectado en `frmMenu`.

### Fase 2 — Implementación inicial completa en `LaberintoIA_TKinter`
- Se creó la carpeta `LaberintoIA_TKinter` y `Resources/` con todos los recursos convertidos a formato nativo Tkinter.
- Se implementaron `WinFormsControls.py`, `NonPlayerCharacter.py`, `Walker.py`, `frmBeginnerManual.py`, `frmBeginnerAutomaticRight.py`, `frmBeginnerAutomaticLeft.py`, `frmMenu.py` y `Program.py`.
- Inicialmente se añadió soporte simétrico para Mano Izquierda (`RapidMovementWithAILeft`, `PausedMovementWithAILeft`, `frmBeginnerAutomaticLeft.py` y `button1` en `frmMenu.py`), verificando su funcionamiento en 59 ticks.

### Fase 3 — Depuración solicitada: eliminación total de Mano Izquierda
- Por decisión del usuario tras confirmar la configuración deseada (**dejar únicamente Mano Derecha y Manual, eliminando todo rastro de Mano Izquierda**), se ejecutaron los siguientes cambios:
  1. **Archivo eliminado**: `LaberintoIA_TKinter/frmBeginnerAutomaticLeft.py` y carpeta caché `__pycache__/`.
  2. **`NonPlayerCharacter.py`**: se eliminaron `RapidMovementWithAILeft`, `PausedMovementWithAILeft` y comentarios añadidos, dejando únicamente los métodos originales del `NonPlayerCharacter.cs` de C#.
  3. **`frmMenu.py`**: se eliminó la importación de `frmBeginnerAutomaticLeft`, el botón `button1` y el manejador `button1_Click`. Se reajustó `btnExit` a `y=129`, `grbMenu` a altura `189` y la ventana a `457×217` para mantener una distribución limpia sin huecos vacíos.
  4. **Auditoría de limpieza**: búsqueda por expresión regular (`AutomaticLeft|AILeft|Izquierda|button1`) en todos los `.py` de `LaberintoIA_TKinter` con **0 coincidencias**.

---

## 6. Verificación y Ejecución

### Resultados de pruebas automatizadas (post-depuración)
- **Mano Derecha (`frmBeginnerAutomaticRight`)**: alcanzó la meta `(17, 16)` en **161 ticks** (idéntico al ejecutable C# original), posición final `picWalker = (542, 443)` y todas las imágenes cargadas correctamente.
- **Manual (`frmBeginnerManual`)**: validado desplazamiento por teclado (`Down` → `(2, 2)`, `picWalker = (192, 68)`), bloqueo contra pared (`0`) y comando de voz (`"right"` → `(2, 3)`, `picWalker = (217, 68)`).

### Comando de ejecución
```powershell
python "LaberintoIA_TKinter\Program.py"
```
