# Pac-Man

Bugs

✅1. Los fantasmas en scatter no matan al jugador (Game.cs:223)
   CheckCollision solo mata cuando g.Status == GhostStatus.normal. Un fantasma en scatter pasa a través de Pac-Man sin
   hacerle nada, y como cada fantasma entra a scatter cada 10 s, pasa seguido. Es el más grave.
   if (g.Status == GhostStatus.normal || g.Status == GhostStatus.scatter)

✅2. Después de "Fin del juego" y reiniciar con R, ya no puedes pasar de nivel (Maze.cs:62)
   SetCells() suma a TotalPellets, pero nunca lo regresa a 0 antes de empezar. En NextLevel funciona de casualidad,
   porque el contador ya vale 0. En cambio, ResetGame llama SetCells() con los pellets que sobraron de la partida
   perdida. El contador queda en sobrantes + total, y nunca llega a 0.
   La solución es poner TotalPellets = 0; al inicio de SetCells().

1/2 3. Solo la primera muerte dura 2 s (Game.cs:251, 279, 295)
   El constructor pone TimeInDead = 2f, pero ResetPositions, ResetGame y NextLevel lo regresan a 5f. Te conviene una
   constante const float DeadTime = 2f; y usarla en los cuatro lugares. Lo mismo aplica a TimeToLife y TimeToNext.

✅4. El scatter/chase se desincroniza entre fantasmas (Ghost.cs:274, SetNormal)

- Cada fantasma tiene su propio TimeToScatter, y solo avanza cuando el fantasma ya salió de la casa. Como Blinky,
  Pinky, Inky y Clyde salen en momentos distintos, cada uno entra a scatter en un momento distinto.
- SetNormal() pone TimeToScatter = 10f. Por eso comerte un power pellet o un fantasma reinicia el contador de chase de
  ese fantasma.
- Al salir de scatter a normal no hay reversa. En el original, el fantasma da media vuelta en los dos cambios de modo.
- En el frame en que entra a scatter (CheckToBeScatteCounter), igual llama ChooseDirection con el objetivo de chase.
  Es un detalle menor.

✅5. Si te matan en el mismo frame en que comes el último pellet, pierdes una vida (Game.cs:106)
   CheckEndLevel cambia el estado a NextLevel, pero en ese mismo frame todavía corren MoveGhost y CheckCollision. Si un
   fantasma te toca, KillPlayer sobrescribe el estado y te quita la vida. Agrega un return cuando se completa el nivel:
   if (CheckEndLevel()) break; // que devuelva bool

✅6. Warning CS8602 (Game.cs:193)
   Ahora el warning sale por blinky, que viene de un FirstOrDefault. Usa Ghosts.First(...) o guarda a Blinky en un campo
   desde el constructor.

Mejoras

- Separar el modo del estado. scatter y normal son modos globales del nivel, mientras que scared y dead son estados de
  cada fantasma. Te recomiendo mover el timer de modo a Game, con un GhostMode CurrentMode y una tabla de tiempos
  como la del original: 7/20/7/20/5/20/5/∞. Cuando cambie el modo, llama g.Reverse() en los fantasmas que estén en
  normal. Con eso se arreglan todos los puntos del bug 4, y en BaseMove solo eliges el objetivo según el modo.
- Extraer Reverse(). SetScared y SetScatter repiten GetReverse y la invalidación de LastCell. Sácalo a un método
  Reverse().
- ResetPositions, NextLevel y ResetGame repiten las mismas 5 o 6 líneas para reiniciar al jugador y a los fantasmas.
  Extráelas a un ResetActors().
- Detalles chicos:
  - Hay una variable sin usar: var change = TimeScared; (Ghost.cs:163).
  - Hay typos en CheckInScatteCounter y CheckToBeScatteCounter.
  - EatedGhosts debería ser EatenGhosts.
  - setScared debería ser SetScared.
  - "Pack-Man" en la pantalla de inicio debería ser "Pac-Man".
- Parámetros de Reset(). Ahora que Blinky empieza dentro de la casa, el punto ?? 4 del README ya no aplica. Puedes
  quitar los parámetros outOfRoom/canUseDoor de Reset() y también los del constructor, porque los cuatro fantasmas
  usan los mismos valores.

Lo que falta

1. Contador de nivel y dificultad. Un Level que se muestre en pantalla, y que en cada nivel suba la velocidad de los
   fantasmas y baje TimeScared. Hoy el nivel 5 es idéntico al nivel 1.
2. Scatter/chase global, como se describe en las mejoras.
3. Vida extra a los 10,000 puntos y high score. Para el high score basta un archivo de texto.
4. Fruta bonus. Aparece después de 70 y 170 pellets comidos.
5. Mostrar los puntos al comer un fantasma (200/400/…) en su posición, con un congelamiento corto.
6. (Opcional) Aceptar las flechas durante Ready para que el primer giro no se pierda.

Te sugiero empezar por los bugs 1 y 2, que se notan en el juego y cada uno se arregla con una línea. Después sigue el
scatter global, que resuelve el bug 4 completo.

IA de los fantasmas. En cada intersección, el fantasma elige la casilla vecina más cercana a un objetivo, y no puede dar media vuelta. El objetivo cambia según el fantasma: - Blinky: la casilla del jugador. - Pinky ('r'): 4 casillas delante del jugador. - Inky ('i'): un vector calculado desde Blinky. - Clyde ('c'): persigue al jugador, pero si está a menos de 8 casillas se va a su esquina.
