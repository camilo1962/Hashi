# Puentes Hashi

Un juego de puzles de puentes desarrollado con **Unity** para Android. Conecta las islas, respeta las cifras y forma una sola red. Incluye niveles generados automáticamente, cuatro dificultades y opciones de personalización.

## Cómo jugar

1. Elige una dificultad y empieza o continúa una partida.
2. Desliza desde una isla hacia otra en horizontal o vertical para crear un puente.
3. Repite el gesto o toca el puente para añadir una segunda línea, si es posible, o quitarlo.
4. Completa el número de puentes indicado en cada isla y conecta todas las islas en una sola red.

### Reglas

- Solo se pueden unir islas vecinas en horizontal o vertical.
- Entre dos islas puede haber como máximo **dos puentes**.
- Los puentes no pueden cruzarse ni pasar por otra isla.
- Una isla puede tener hasta **ocho conexiones** en total.
- La marca de isla completa indica que tiene el número de puentes pedido, pero no garantiza que estén colocados correctamente.

El juego incluye un tutorial breve en el menú principal.

## Características

- **Cuatro dificultades:** fácil, medio, difícil y muy difícil.
- **Puzles automáticos:** el tamaño del tablero aumenta a medida que avanzas. El generador comprueba que los tableros aceptados tengan una solución única y evita repetir los registrados en la partida actual. La búsqueda tiene un límite de intentos; si no encuentra uno, permite volver a intentarlo.
- **Progresión:** al llegar al nivel 50 puedes seguir jugando en la misma dificultad o cambiar de dificultad.
- **Pistas:** 3 en fácil, 4 en medio, 5 en difícil y 6 en muy difícil por puzle. Una pista señala un puente incorrecto en rojo o ayuda a colocar uno.
- **Partidas y récords:** guarda el progreso por dificultad y registra la mejor racha de puzles resueltos seguidos. Al rendirte puedes conservar el puzle para continuarlo, pero la racha vuelve a cero.
- **Personalización:** elige el aspecto de las islas y el color y grosor de los puentes. El indicador de isla completa se puede ocultar.
- **Audio y celebración:** controles independientes para música y efectos, y confeti al completar un puzle.
- **Pantalla adaptable:** compatible con las orientaciones horizontal y vertical.

El progreso se guarda localmente en el dispositivo. Si se eliminan los datos de la aplicación o se desinstala, los guardados pueden perderse.

## Abrir el proyecto en Unity

1. Clona el repositorio o descarga sus archivos:

   ```bash
   git clone https://github.com/camilo1962/Hashi.git
   ```

2. En **Unity Hub**, añade la carpeta descargada como proyecto existente y ábrela. El proyecto compartido se creó con **Unity 2022.3.29f1**; si utilizas otra versión, comprueba la compatibilidad.
3. Abre la escena `Assets/Scenes/MainMenu.unity` y pulsa **Play**.

Para compilar para Android, instala desde Unity Hub el módulo **Android Build Support** y sus herramientas necesarias. En Unity, selecciona Android en **File → Build Settings**, comprueba las escenas incluidas y compila. Prueba la aplicación en un dispositivo real, especialmente el giro, los controles y la reanudación de partidas.

## Estructura principal

- `Assets/Scenes/`: escenas del juego.
- `Assets/Scripts/`: lógica de juego, generador, menús y componentes.
- `Assets/Images/`: imágenes y sprites.
- `Assets/Editor/`: herramientas y comprobaciones para el editor de Unity.
- `Packages/` y `ProjectSettings/`: dependencias y configuración del proyecto.

## Autor y uso

Proyecto de **Camilo Puertas Sánchez**.

El repositorio no especifica por ahora una licencia. Consulta con el autor antes de reutilizar el código o los recursos; algunos materiales de terceros pueden tener sus propias condiciones.
