# Práctica Sensores – Interfaces Multimodales (Unity 6000.6.3f1, Input System 1.20)

## Escenas (`Assets/Scenes`)
- **Sensores**: UI con los valores de todos los sensores (`SensorsDisplay.cs`), brújula y GPS.
- **Personaje**: personaje que mira al norte (brújula + `Quaternion.Slerp`, landscape izquierda), se mueve con el acelerómetro (z invertida, zona muerta 0,1), se detiene fuera del rango GPS (Death tras `secondsToDeath`; al volver, Idle), Attack al tocar y Jump con pico de aceleración vertical (`CharacterSensorController.cs`). Animator en `Assets/Animation/Personaje.controller`.
- Menú `Practica > Construir escenas` regenera todo.

## Mediciones: variación de los datos
Las mediciones se han hecho en casa, en lugar de en la ESIT. Los datos se han transcrito de un vídeo grabado con el móvil mostrando la escena Sensores mientras se mueve el móvil por la habitación (8,2 s, una lectura por segundo). El texto se ve con reflejos y algo desenfocado: los valores con "≈" son los que no se leen con total claridad y "—" los que no se pudieron leer.

| t (s) | Luz (lux) | Presión (hPa) | Brújula `trueHeading` (°) | Acelerómetro (x, y, z) | Campo magnético (µT) |
|---|---|---|---|---|---|
| 0 | 2,0 | 956,2 | ≈85,8 | (0,07; −0,95; ≈−0,43) | (≈45; —; 16,3) |
| 1 | 376,0 | 956,2 | ≈92,5 | (0,01; −0,92; −0,47) | (52,?; —; 35,6) |
| 2 | 373,0 | 956,1 | ≈96,0 | (0,00; ≈−0,90; −0,48) | (50,3; —; —) |
| 3 | 263,0 | 956,1 | 103,0 | (≈−0,04; ≈−0,98; ≈−0,31) | (34,0; ≈90,9; 27,0) |
| 4 | ≈160 | ≈956,2 | ≈110 | (−0,04; ≈−0,99; −0,47) | (≈37; —; —) |
| 5 | 183,0 | 956,2 | ≈105 | (≈−0,04; −0,86; −0,50) | (40,2; ≈98,8; ≈40,8) |
| 7 | 218,0 | 956,1 | ≈138 | (−0,09; −0,95; −0,29) | (25,2; 30,4; ≈42) |

Resto de sensores en todo el vídeo: giroscopio y aceleración lineal cercanos a 0, proximidad 5,0 cm, contador de pasos 0, humedad y temperatura ambiente "no disponible" (el móvil no tiene esos sensores) y GPS fijo en 28,48442 / −16,32779 con ±16 m de precisión.

Qué se observa:
- **Luz:** pasa de 2 lux a unos 375 lux en un segundo (el móvil pasa a recibir más luz), y después baja a 263 → ≈160 → 183 y sube a 218 lux al seguir moviéndolo.
- **Brújula:** crece de ≈86° a ≈138° mientras se gira el móvil, y es lo que mueve la escena en la pantalla del personaje.
- **Campo magnético:** cambia de forma clara al girar y mover el móvil (x pasa de ≈45 a 25 µT).
- **Presión:** prácticamente constante (956,1–956,2 hPa), como es de esperar sin cambiar de altura.
- **GPS:** sin cambios, porque el móvil no sale de la habitación.

## Notas
- Asset del personaje: no se ha usado el asset que indicó la profesora, porque la Asset Store no me estaba funcionando bien. Por eso opté por reutilizar un personaje que ya tenía instalado.
- Personaje: Footman (Mini Legion, de la práctica 3) en `Assets/Footman`. Clips usados: Idle, Run (adelante/atrás con speed -1 y diagonales), Walk (laterales), Attack01 y Death. No existen clips laterales ni de salto: Jump reutiliza Victory.
- Rango GPS por defecto: caja de ~120 m centrada en la posición de grabación medida con el GPS del móvil (28.48444, −16.32780): lat 28.48384–28.48504, lon −16.32840…−16.32720. Si grabas en otro sitio, ajusta `minLat/maxLat/minLon/maxLon` en el inspector.

## Pruebas automáticas (`Assets/Tests/PlayMode/SensorTests.cs`)
9 pruebas en modo Play con acelerómetro, ratón/toque y GPS simulados (Input System TestFramework). Resultado: 9 de 9 correctas.
Zona muerta (Idle), avance (z negativa → RunForward), retroceso (RunBackward), lateral derecha sin girar, diagonales adelante-izquierda y adelante-derecha, Attack al tocar, Jump con pico vertical, y fuera de rango GPS (ignora el acelerómetro, Idle, Death tras `secondsToDeath`, y Idle al volver).
No cubierto en PC: la brújula real (`Input.compass`), los sensores reales y la ejecución en un móvil; hay que comprobarlos en el dispositivo.

## Verificado en un móvil real (Samsung SM-G990B, Android)
- Escena Sensores: se leen acelerómetro, giroscopio, gravedad, actitud, aceleración lineal, campo magnético, luz, presión y proximidad. Humedad y temperatura ambiente no existen en este móvil ("no disponible"); el contador de pasos marca 0.
- Brújula (`Input.compass.trueHeading`) y GPS (`Input.location`) funcionan. Para que `Input.compass` funcione hay que tener "Active Input Handling = Both" (Project Settings > Player), ya configurado.
- Escena Personaje: el Footman se dibuja (materiales convertidos a URP/Lit con `Practica > Convertir materiales Footman a URP`) y el botón "Cambiar escena" funciona.
- Capturas en `Builds/capturas/`.
- Fuera del rango GPS el personaje pasa a Idle y luego a Death: el rango por defecto es el del jardín de la ESIT y es aproximado, así que si pruebas en otro sitio ajusta `minLat/maxLat/minLon/maxLon`.

## Vídeo del personaje

<video src="WhatsApp%20Video.mp4" controls width="640"></video>

[Ver el vídeo (WhatsApp Video.mp4)](WhatsApp%20Video.mp4)

## Guía para el vídeo del informe
1. Instalar `Builds/PrSensores.apk`; permitir la ubicación al abrir.
2. El botón "Cambiar escena" (arriba a la derecha) alterna entre las dos escenas. Escena **Sensores** (la primera): grabar los valores en el laboratorio y en el jardín de la ESIT y rellenar la tabla de arriba.
3. Escena **Personaje**: girar sobre sí mismo (sigue mirando al norte), inclinar el móvil (movimiento y animaciones), tocar (Attack), sacudir hacia arriba (Jump), salir del rango GPS (Idle y luego Death) y volver (Idle).
- APK generado en `Builds/PrSensores.apk` (Android, IL2CPP, ARM64, landscape izquierda). Para recompilar: menú `Practica > Compilar APK`. Nota: el paquete `com.unity.ai.assistant` (y su dependencia `app-ui`) no compila para Android en 6000.6.3f1; hay que quitarlo del manifest antes de compilar el APK.
