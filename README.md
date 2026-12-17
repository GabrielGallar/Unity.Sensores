# Unity.Sensores
Segunda práctica de interfaces multimodales de la asignatura "Interfaces Inteligentes"


## Hitos Ejercicio1 (Imprimirsensores.cs)
- Crear el proyecto en Unity: configurar el proyecto para Android y preparar la escena principal.

- Detectar los sensores disponibles: utilizar el sistema de entrada de Unity para identificar los sensores que incorpora el dispositivo móvil.
  
- Obtener los valores de los sensores: acceder a las lecturas de los sensores disponibles, como acelerómetro, giroscopio, gravedad, orientación, campo magnético, luz, proximidad, presión, temperatura y humedad, entre otros.

- Mostrar los datos en la interfaz (UI): crear una interfaz que muestre los valores de los sensores y permita consultar la información de todos ellos.

- Actualizar los valores en tiempo real: implementar la lectura periódica de los sensores para que los datos mostrados se actualicen mientras se utiliza la aplicación.

- Adaptar la interfaz al dispositivo móvil: organizar los datos para que puedan visualizarse correctamente en la pantalla, utilizando un Scroll View si es necesario.

- Generar e instalar el APK: compilar la aplicación para Android e instalarla en el móvil para comprobar su funcionamiento.

- Comprobar las lecturas en el laboratorio: ejecutar la aplicación en el laboratorio de la ESIT y registrar en el README una medida de los valores obtenidos.

- Comprobar las lecturas en el jardín de la ESIT: repetir las mediciones en el jardín y añadir al README los valores registrados.

- Documentar los resultados: completar el README incluyendo las mediciones de ambos lugares y las diferencias observadas entre ellas.

MEDIDAS LABORATORIO
<img width="2232" height="1080" alt="LaboratorioM" src="https://github.com/user-attachments/assets/5136f130-5d1a-4cec-ad23-5c44993e7b26" />

MEDIDAS JARDINES
<img width="2238" height="1080" alt="JardinesM" src="https://github.com/user-attachments/assets/a3c38a52-1d97-420d-8edf-a471ee5905a3" />


## Hitos Ejercicio2 (ControladorPersonaje.cs)
- Preparar el proyecto en Unity: importar el personaje Female Warrior Assassin, configurar la escena y preparar la aplicación para Android.

- Configurar la orientación de pantalla: establecer la orientación horizontal izquierda mediante Screen.orientation = ScreenOrientation.LandscapeLeft.

- Implementar la orientación hacia el norte: activar el GPS y la brújula (Input.location.Start() e Input.compass.enabled = true) y utilizar Input.compass.trueHeading para que el personaje mire siempre hacia el norte, aplicando una rotación suave mediante Quaternion.Slerp.

- Implementar el movimiento con el acelerómetro: controlar el desplazamiento del personaje según la inclinación del dispositivo:
  - Movimiento hacia delante y atrás mediante el eje Z, invirtiendo su valor.
  - Movimiento lateral mediante el eje X, manteniendo la orientación hacia el norte.
  - Establecer una zona muerta para evitar movimientos provocados por pequeñas vibraciones.

- Configurar las animaciones de movimiento: integrar el Blend Tree del Animator para reproducir las animaciones Idle, RunForward, RunBackward, RunLeft, RunRight y las correspondientes diagonales, según la dirección del desplazamiento.

- Implementar el control mediante GPS: obtener la posición del dispositivo con Input.location.lastData y establecer los límites válidos de latitud y longitud.

- Controlar la salida del rango GPS: detener el movimiento cuando el dispositivo salga del rango establecido, ignorar las lecturas del acelerómetro y reproducir Idle. Si permanece fuera del rango durante más del tiempo configurado, activar la animación Death. Al regresar al rango, reiniciar el personaje en Idle.

- Implementar la acción Attack: detectar los toques en la pantalla mediante Touchscreen.current.primaryTouch o Input.GetTouch y activar la animación Attack mediante un parámetro Trigger del Animator.

- Implementar la acción Jump: detectar un pico brusco de aceleración en el eje vertical, establecer un umbral configurable y activar la animación Jump mediante un parámetro Trigger del Animator.

- Configurar las transiciones del Animator: asegurar que las acciones Attack y Jump se ejecuten una sola vez y que, al finalizar, el personaje vuelva al estado de movimiento.

- Generar e instalar el APK: compilar la aplicación para Android e instalarla en el dispositivo móvil.

- Realizar las pruebas de funcionamiento.

  
<img width="718" height="320" alt="GIF_20261214_02" src="https://github.com/user-attachments/assets/2d822166-e704-4218-be7d-cc744e622c83" />
