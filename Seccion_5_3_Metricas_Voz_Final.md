# 5.3. Métricas del proyecto Reconocimiento de Voz Tkinter/Visual Basic

## 5.3.1. Métricas estáticas y arquitectura

La comparación se realizó sobre las adaptaciones del modo manual con reconocimiento de voz. Ambas versiones utilizan la misma matriz de 19 × 19 celdas, con inicio en `(1, 2)` y meta en `(17, 16)`. La implementación Tkinter utiliza `sounddevice`, `numpy` y `SpeechRecognition`; Visual Basic utiliza `System.Speech.Recognition` con el reconocedor local de Windows `MS-1033-80-DESK`.

| Métrica | Tkinter | Visual Basic | Observación |
|---|---:|---:|---|
| Matriz | 19 × 19 | 19 × 19 | Igual en ambas versiones |
| Total de celdas | 361 | 361 | Igual |
| Inicio | `(1, 2)` | `(1, 2)` | Igual |
| Meta | `(17, 16)` | `(17, 16)` | Igual |
| Control por teclado | Sí | Sí | Validado |
| Control por voz | Sí | Sí | Validado en sus respectivos entornos |
| Reconocimiento | Google Speech mediante `SpeechRecognition` | `System.Speech.Recognition` offline | Tecnologías diferentes |
| Ejecución del audio | Hilo separado | Reconocimiento asíncrono | No bloquean la interfaz |

En Visual Basic se contabilizaron 167 líneas de código fuente principales: 119 en `Program.vb` y 48 en `Walker.vb`. El proyecto contiene 2 archivos de código principales y el archivo `.vbproj`. La matriz contiene 232 paredes, 127 caminos, una entrada y una meta, sin diferencias respecto a la matriz original en C#.

## 5.3.2. Entornos y configuración de prueba

| Parámetro | Tkinter | Visual Basic |
|---|---|---|
| Sistema operativo | Arch Linux | Windows 11 Pro 64 bits |
| Interfaz | Tkinter | Windows Forms |
| Motor de voz | `SpeechRecognition` + Google Speech | `System.Speech.Recognition` |
| Micrófono | Entrada PulseAudio/PipeWire | Micrófonos Realtek(R) Audio |
| Idioma probado | Español e inglés | Inglés (`en-US`) |
| Conexión requerida | Sí, para Google Speech | No, motor local de Windows |
| Pruebas de voz | Comandos funcionales verificados | 20 comandos medidos |

En Visual Basic fue necesario configurar explícitamente la cultura `en-US` tanto en `SpeechRecognitionEngine` como en `GrammarBuilder`. Sin esta coincidencia, Windows produce un error por incompatibilidad entre la cultura del reconocedor y la gramática.

## 5.3.3. Métricas funcionales de reconocimiento

Visual Basic fue probado con cinco repeticiones por cada comando. Se evaluaron `right`, `left`, `up` y `down`. La precisión se calculó como:

`Precisión = comandos reconocidos correctamente / comandos evaluados × 100`

| Comando | Evaluados | Reconocidos | Rechazados | Precisión | Tiempo total promedio (ms) |
|---|---:|---:|---:|---:|---:|
| right | 5 | 5 | 0 | 100 % | 497.4849 |
| left | 5 | 3 | 2 | 60 % | 335.2599 |
| up | 5 | 4 | 1 | 80 % | 422.6446 |
| down | 5 | 5 | 0 | 100 % | 464.4524 |
| **Total** | **20** | **17** | **3** | **85 %** | **441.5320** |

No se registraron falsos positivos. En los 17 comandos reconocidos, los 17 movimientos fueron válidos. Además, se reconoció un comando dirigido contra una pared y el movimiento fue bloqueado correctamente.

En Tkinter se verificó funcionalmente la captura por micrófono y el movimiento mediante comandos en español e inglés. Debido a que las pruebas de Tkinter no utilizaron el mismo protocolo de cinco repeticiones ni el mismo cronómetro que Visual Basic, no se presenta una comparación numérica directa de precisión o latencia entre ambos motores.

## 5.3.4. Descomposición del tiempo de respuesta en Visual Basic

El tiempo total se dividió en reconocimiento de voz y actualización de la interfaz. Esto permite distinguir el costo del motor de voz del costo de mover el personaje.

| Componente | Promedio (ms) | Participación |
|---|---:|---:|
| Reconocimiento acústico y gramática | 436.2154 | 98.80 % |
| Movimiento, `BeginInvoke` y redibujado | 5.3166 | 1.20 % |
| Lógica pura de `Walker.Move` | 0.000470 | Menor al 0.001 % |
| **Tiempo total promedio** | **441.5320** | **100 %** |

El mayor costo corresponde al reconocimiento acústico. La lógica de la matriz es prácticamente instantánea y el redibujado de los 361 paneles representa una fracción pequeña del tiempo total.

| Comando | Promedio (ms) | Mínimo (ms) | Máximo (ms) |
|---|---:|---:|---:|
| right | 497.4849 | 439.8519 | 524.0191 |
| left | 335.2599 | 254.2129 | 436.7228 |
| up | 422.6446 | 249.9674 | 872.6525 |
| down | 464.4524 | 377.4581 | 562.9328 |
| **Global** | **441.5320** | **249.9674** | **872.6525** |

## 5.3.5. Comparación de teclado y lógica de matriz

Como control adicional, se midió el modo de teclado y la función de movimiento aislada.

| Plataforma / modo | Promedio por movimiento | Mínimo | Máximo |
|---|---:|---:|---:|
| Visual Basic, teclado UI | 10.7234 ms | 7.9148 ms | 17.0563 ms |
| Visual Basic, `Walker.Move` aislado | 0.000470 ms | 0.000200 ms | 0.002700 ms |

El resultado demuestra que el tiempo de la interfaz proviene principalmente del redibujado del tablero, no de la validación matricial.

## 5.3.6. Pruebas funcionales

| Prueba | Tkinter | Visual Basic |
|---|---|---|
| Inicio en `(1, 2)` | Aprobada | Aprobada |
| Movimiento por teclado | Aprobada | 20/20 válidos |
| Reconocimiento de comandos de voz | Funcional | 17/20 reconocidos |
| Bloqueo contra paredes | Aprobada | 1/1 por voz y 4/4 por teclado |
| Detección de meta | Aprobada | Aprobada mediante recorrido de 54 pasos |
| Bloqueo posterior a la meta | Implementado | Implementado |
| Continuidad sin micrófono | Control por teclado disponible | Control por teclado disponible |

En Visual Basic se probó también el comportamiento ante ausencia de entrada de audio. El error del reconocedor se captura mediante `Try/Catch` y la aplicación continúa disponible para control por teclado sin cerrarse.

## 5.3.7. Gráficos propuestos

Para presentar los resultados se utilizaron cuatro gráficos:

1. **Precisión por comando:** gráfico de columnas con `right = 100 %`, `left = 60 %`, `up = 80 %` y `down = 100 %`.
2. **Tiempo promedio por comando:** gráfico de columnas con los cuatro promedios de latencia.
3. **Distribución de latencia:** gráfico de barras con reconocimiento, UI y lógica pura.
4. **Reconocidos frente a rechazados:** gráfico de columnas con 17 comandos reconocidos y 3 rechazados.

La hoja de cálculo contiene una pestaña con los datos base y otra con los resúmenes utilizados por los gráficos.

## 5.3.8. Análisis de resultados

Visual Basic alcanzó una precisión global de 85 % en 20 comandos hablados. `right` y `down` alcanzaron 100 %, mientras que `left` obtuvo 60 % y `up` 80 %. Los tres rechazos fueron producidos por `SpeechRecognitionRejected` y no generaron movimientos incorrectos.

El tiempo total promedio fue de 441.5320 ms. El reconocimiento acústico representó el 98.80 % de la latencia, mientras que la actualización visual ocupó el 1.20 %. La función matricial tardó 0.000470 ms en promedio, por lo que no constituye un cuello de botella.

Tkinter y Visual Basic conservaron la misma lógica de validación del laberinto. La diferencia principal está en el motor de voz: Tkinter utiliza un servicio de reconocimiento mediante `SpeechRecognition`, mientras que Visual Basic utiliza el reconocedor local de Windows. Por esa razón, la precisión y el tiempo deben analizarse como resultados de cada entorno, no como una comparación directa realizada bajo condiciones idénticas.

## 5.3.9. Conclusiones

Las pruebas confirman que la versión Visual Basic implementa funcionalmente el reconocimiento de voz, el control por teclado, la validación contra paredes y la detección de la meta. El resultado global de 17 comandos reconocidos de 20 evaluados demuestra una precisión del 85 %, sin falsos positivos y con movimientos válidos en todos los comandos aceptados.

La arquitectura asíncrona permite que la interfaz permanezca operativa mientras se procesa el audio. La principal oportunidad de mejora consiste en aumentar la precisión de los comandos `left` y `up`, utilizando frases más largas, calibración de ruido o un reconocedor configurado para el idioma del usuario.
