# Documentación Técnica — `LaberintoIA_VBNet`

Este documento registra la arquitectura, el desarrollo, las decisiones técnicas de conversión y las pruebas de validación correspondientes a la adaptación del sistema `WinAppLaberynth` (C# Windows Forms) hacia **Visual Basic .NET (Windows Forms)** en la carpeta `LaberintoIA_VBNet`.

---

## 1. Objetivo y Reglas de Migración

El sistema fue convertido desde **Visual Studio C# (.NET Framework 4.7.2)** a **Visual Basic .NET (.NET Framework 4.7.2)** bajo las mismas reglas de fidelidad estricta aplicadas en `LaberintoIA_TKinter`:
- Conservar únicamente **Regla de la Mano Derecha** y **Modo Manual (Teclado + Reconocimiento de Voz)**, sin ningún rastro de la Regla de la Mano Izquierda (`frmBeginnerAutomaticLeft` ni `button1`).
- Preservar al 100% el modelo matemático, la matriz `19 × 19`, las convenciones de nombres (`mMatrix`, `mRow`, `mColumn`, `mM`, `mN`, `mDirection`, `mMiliseconds`, `ObjectNPC`, `ObjectWalker`, `picWalker`, `tmrBeginner`, `frm*`, `btn*`, `txt*`, `grb*`), las firmas de métodos y la estructura exacta de bifurcaciones e indentación.
- Mantener la misma plataforma nativa `.NET Framework 4.7.2` (`System.Windows.Forms`, `System.Drawing`, `System.Speech`) sin dependencias externas de NuGet, abriendo directamente en Visual Studio y compilando mediante `dotnet build`.

---

## 2. Arquitectura Final del Proyecto

### 2.1 Estructura de Archivos

```text
LaberintoIA_VBNet/
├── LaberintoIA_VBNet.sln                          # Solución de Visual Studio
├── VBNet_manoder.md                               # Este documento técnico
└── WinAppLaberynth/
    ├── WinAppLaberynth.vbproj                     # Proyecto VB.NET (net472, WinExe, WinForms)
    ├── Program.vb                                 # Punto de entrada (Module Program -> Main)
    ├── frmMenu.vb / frmMenu.Designer.vb           # Menú principal (Manual, Mano Derecha, Salir)
    ├── frmBeginnerManual.vb / .Designer.vb        # Modo manual (teclado + System.Speech)
    ├── frmBeginnerAutomaticRight.vb / .Designer.vb# Modo automático (Regla de la Mano Derecha)
    ├── NonPlayerCharacter.vb                      # Enum Direction + clase NonPlayerCharacter
    ├── Walker.vb                                  # Clase Walker (teclado y reconocimiento de voz)
    └── Resources/
        ├── Laberinto1.jpg                         # Fondo del laberinto (475x475 px)
        ├── raton perez.jpg                        # Ratón decorativo (75x105 px)
        ├── ima_queso.gif                          # Queso meta (75x75 px)
        ├── picWalker.gif                          # Sprite animado del personaje (25x25 px)
        └── raton.jpg                              # Recurso auxiliar (25x25 px)
```

### 2.2 Correspondencia 1-a-1 con C# WinForms

| Archivo en C# (`WinAppLaberynth`) | Archivo en VB.NET (`LaberintoIA_VBNet`) | Responsabilidad |
| :--- | :--- | :--- |
| `Program.cs` | `Program.vb` | Módulo de entrada (`<STAThread()> Public Sub Main()`) que lanza `frmMenu`. |
| `frmMenu.cs` + `.Designer.cs` | `frmMenu.vb` + `.Designer.vb` | Menú principal (`457 × 217`) con `btnBeginnerManual`, `btnBeginnerAutomatic` y `btnExit`. |
| `frmBeginnerManual.cs` + `.Designer.cs` | `frmBeginnerManual.vb` + `.Designer.vb` | Formulario `637 × 585`, matriz `19 × 19`, `KeyDown` y motor `System.Speech.Recognition`. |
| `frmBeginnerAutomaticRight.cs` + `.Designer.cs` | `frmBeginnerAutomaticRight.vb` + `.Designer.vb` | Formulario `632 × 585`, matriz `19 × 19`, `btnSolve`, `btnExit` y `tmrBeginner` (`50 ms`). |
| `NonPlayerCharacter.cs` | `NonPlayerCharacter.vb` | `Enum Direction`, sensores `Observe*Side`, actuadores `Move*Side`, `RapidMovementWithAI` y `PausedMovementWithAI`. |
| `Walker.cs` | `Walker.vb` | Gestión de matriz, movimientos `Move*Side`, `InitializeGrammar`, `ControlMovesInLaberynth` y `ControlSpeechMoves`. |

---

## 3. Decisiones Técnicas de Conversión C# → Visual Basic .NET

1. **Límites superiores de arreglos bidimensionales**:
   - En C#, `new int[r, c]` reserva dimensiones `0..r-1` por `0..c-1`.
   - En VB.NET, `New Integer(r, c) {}` especifica el **índice superior inclusivo** (creando `(r+1) × (c+1)`). Por ello, `CreateMatrix` emplea `mMatrix = New Integer(r - 1, c - 1) {}` y los ciclos recorren `0 To mM - 1` y `0 To mN - 1`, manteniendo exactamente `19 × 19` celdas.
2. **Evaluación en cortocircuito (`AndAlso`)**:
   - Se tradujo `&&` de C# a `AndAlso` en VB.NET (en lugar de `And`) para garantizar semántica idéntica de evaluación en cortocircuito en todas las condiciones de `RapidMovementWithAI` y `PausedMovementWithAI`.
3. **Configuración limpia del proyecto SDK-style en `net472`**:
   - `<RootNamespace></RootNamespace>` vacío para evitar doble anidamiento de espacios de nombres al declarar explícitamente `Namespace WinAppLaberynth ... End Namespace` en cada archivo `.vb`.
   - `<MyType>Empty</MyType>` y `<StartupObject>WinAppLaberynth.Program</StartupObject>` para conservar el punto de entrada explícito `Program.Main()` equivalente a `Program.cs`.
4. **Carga confiable de recursos visuales**:
   - Las imágenes de `Resources/` se copian automáticamente al directorio de salida (`PreserveNewest`) y se cargan mediante `LoadResourceImage()` en `*.Designer.vb` (usando `Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName)`), evitando problemas de serialización binaria `.resx` y preservando la animación nativa de `picWalker.gif` e `ima_queso.gif`.
5. **Compatibilidad nativa con `System.Speech`**:
   - Al compilar contra `.NET Framework 4.7.2`, `Walker.vb` y `frmBeginnerManual.vb` utilizan directamente `System.Speech.Recognition` y `System.Speech.Synthesis` del sistema, igual que en C#, manteniendo el bloque `Try ... Catch` en `StartSpeech()`.

---

## 4. Compilación y Verificación Automatizada

- **Compilación**: `dotnet build "LaberintoIA_VBNet\LaberintoIA_VBNet.sln"` → **Compilación correcta: 0 advertencias, 0 errores** (`WinAppLaberynth.exe`).
- **Pruebas ejecutadas sobre el ensamblado compilado (`WinAppLaberynth.exe`)**:
  - **Menú (`frmMenu`)**: verificados únicamente `btnBeginnerManual`, `btnBeginnerAutomatic` y `btnExit` (sin `button1`).
  - **IA Mano Derecha (`frmBeginnerAutomaticRight` + `NonPlayerCharacter`)**: alcanzó `(mRow = 17, mColumn = 16)` en exactamente **161 ticks** con `picWalker = (542, 443)` px (coincidencia exacta 1:1 con C# y Python/Tkinter).
  - **Manual (`frmBeginnerManual` + `Walker`)**: validados `LocalizeStart()` en `(1, 2)`, desplazamiento `Keys.Down` a `(2, 2)`, bloqueo contra muro `0` en `Keys.Left`, desplazamiento `Keys.Right` a `(2, 3)` (`picWalker = (217, 68)`) e inicialización de gramática de voz (`Elements`).
  - **Recursos en `bin\Debug\net472\Resources`**: verificados los 5 archivos de imagen copiados correctamente.
