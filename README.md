# Proyecto Final: Talento Tech Unity 3D

Esta es la entrega del proyecto final para el curso de Talento Tech Unity 3D, desarrollado a lo largo del cuatrimestre.

## Descripción General

**Escabio Interplanetario** es un juego _collectathon_ en 3D donde el jugador controla a un alien que desciende a un parque con la misión de recolectar todas las botellas de vino repartidas por el mapa antes de que se agote el tiempo, para luego regresar a su OVNI y escapar.

## Controles

- **Avanzar / Retroceder:** Teclas `W` y `S`.
- **Girar (Izquierda / Derecha):** Teclas `A` y `D`.
- **Saltar:** Tecla `Espacio`.
- **Silenciar / Activar sonido:** Tecla `N`.

_(Nota: Si en tu proyecto el giro también responde a flechas o una tecla específica, podés ajustarlo en esta sección)._

## Interfaz (HUD)

Durante la partida, la pantalla muestra la información clave en tiempo real:

- **Temporizador:** Cuenta regresiva del tiempo restante para completar la misión.
- **Contador de botellas:** Progreso de botellas recolectadas sobre el total de **9 botellas**.

## Mecánicas de Juego

### Recolección y Tiempo

El mapa cuenta con **9 botellas de vino** distribuidas en distintos puntos del escenario:

- Cada vez que el alien recoge una botella, el temporizador suma **+5 segundos** adicionales.
- Una vez recolectadas las 9 botellas, se habilita la extracción y el jugador debe volver al **OVNI** en el punto de inicio para completar la partida.

### Movimiento y Exploración

El jugador debe desplazarse por el escenario, girar para orientarse y saltar obstáculos o desniveles para alcanzar todas las botellas antes de que el reloj llegue a cero.

## Fin del Juego

- **Victoria:** Se alcanza al recolectar las 9 botellas de vino y regresar al OVNI dentro del límite de tiempo.
- **Derrota (_Game Over_):** Ocurre si el temporizador llega a `0` antes de completar la recolección y volver a la nave, desplegando opciones para **Reiniciar la partida** o **Volver al Menú Principal**.

## Créditos y Recursos

- **Motor de juego:** Unity 6 (3D)
- **Assets y audio:** Recursos utilizados para el desarrollo académico del curso Talento Tech Unity 3D _(podés detallar aquí los packs específicos de modelos 3D, música o efectos de sonido si querés listarlos con enlace)_.

## Autor

**Leandro Raul Ferrero**

- [GitHub](https://github.com/leaFerrero)
