# STAR BARRAGE

**STAR BARRAGE** es un shooter espacial arcade de scroll vertical. Pilota tu nave a través de oleadas interminables de enemigos, recoge power-ups para sobrevivir y derrota al jefe que cierra cada oleada. Cuantos más enemigos destruyas, más rápido aparecen.

Proyecto desarrollado para la **Actividad 1** de la asignatura Desarrollo de Videojuegos I del Máster en Diseño y Desarrollo de Videojuegos de la UNIR (Universidad Internacional de La Rioja). Parte del prototipo de Space Shooter desarrollado en clase, al que se han añadido nuevas mecánicas y sistemas.

## CARACTERÍSTICAS

- **Oleadas infinitas:** cada oleada termina con un jefe que presenta dos fases. Por debajo de la mitad de su vida, aumenta su velocidad y frecuencia de disparo.
- **Cuatro tipos de enemigos:** básico, zigzag, kamikaze y tirador.
- **Tres power-ups:** vida extra, escudo y disparo triple.
- **Dificultad progresiva:** la frecuencia de aparición de enemigos aumenta conforme se destruyen.
- **Interfaz completa:** menú principal, opciones de volumen, lista de controles, pausa y pantalla de Game Over.
- **Compatibilidad con teclado, ratón y mando**, incluida la navegación por los menús.

## DESCARGA Y APERTURA DEL PROYECTO

El proyecto utiliza **Git LFS (Large File Storage)** para gestionar determinados recursos, como imágenes, audio y otros archivos de gran tamaño.

Se puede obtener el proyecto de dos formas:

- **Descarga ZIP:** utilizar la opción `Code → Download ZIP` de GitHub. El repositorio está configurado para incluir los archivos originales almacenados mediante Git LFS en los archivos ZIP.
- **Clonación del repositorio:** es necesario tener Git LFS instalado y configurado en el equipo. Después de clonar, se pueden descargar los recursos con `git lfs pull` si no se han obtenido automáticamente.

Una vez descargado, abrir el proyecto desde Unity Hub utilizando **Unity 6000.6.8f1**.

**Nota sobre Git LFS:** La descarga de los recursos mediante Git LFS está sujeta a las cuotas de almacenamiento y ancho de banda de GitHub. Si algunos recursos no se descargan correctamente o aparecen errores de importación en Unity, es posible que se haya agotado la cuota disponible de Git LFS del repositorio. En ese caso, clonar el repositorio es la opción más fiable.

## CONTROLES

| Acción | Teclado / Ratón | Mando |
|---|---|---|
| Mover | W, A, S, D | Joystick izquierdo |
| Disparar | Clic izquierdo | Botón derecho |
| Pausa | Esc | Start |

## CRÉDITOS

- **Gráficos, interfaz y efectos de sonido:** Kenney (https://kenney.nl/), licencia CC0. Packs *Space Shooter Remastered*, *UI Pack - Sci-Fi* y *Sci-fi Sounds*.
- **Música:** *Stereotypical 90's space shooter music*, de Jan125, licencia OGA-BY 3.0.  
  https://opengameart.org/content/stereotypical-90s-space-shooter-music
