# Pac-Man

Bugs y problemas nuevos

  ✅1. Pasas el nivel por cuatro métodos y no hace falta (Ghost.cs:115-123, 140, 159, 216).
  SetNormal(level) calcula TimeScared, pero SetScared(level) lo vuelve a calcular cada vez que el fantasma se asusta. Lo
  que calcula SetNormal nunca se usa. Por eso el parámetro level viaja por BaseMove, Revive, CheckScaredCounter y
  SetNormal sin servir para nada.
  - Arreglo: haz un ApplyLevel(int level) en Ghost que guarde NormalSpeed, FrightSpeed y un ScaredDuration. Llámalo
    desde el constructor y desde Reset(). SetScared() usa ScaredDuration, y los otros cuatro métodos ya no necesitan el
    nivel.
  - Esto también arregla que el constructor calcule las velocidades sin tope y Reset() con tope (Ghost.cs:35-36 contra
    135-136).

  ✅2. Desde el nivel 6 los fantasmas son más rápidos que tú.
  NormalSpeed llega al tope de 105 en el nivel 6 (75 + 5·6). El jugador va a 100, así que en una recta Blinky siempre te
  alcanza.
  - Ese 105 lo sugerí yo en la revisión anterior, y fue un error porque el jugador va a 100.
  - Arreglo: pon el tope en 95 o menos. Más o menos así está en el original: los fantasmas van a ~95% de la velocidad de
    Pac-Man.
  - El tope de 105 para FrightSpeed no afecta, porque mientras están asustados tú vas a 160.

  ✅3. El tiempo asustado baja muy despacio (ScaredReduce = 0.2f).
  En el nivel 10 todavía duran 8.2 s, y el mínimo de 3 s se alcanza hasta el nivel 36. Prueba con 0.5 a 1.0 por nivel si
  quieres que se note.

  4. La velocidad del jugador depende de que quede algún fantasma asustado (Game.cs:198-201).
  Si te comes los 4 fantasmas, vuelves a 100 aunque al power pellet todavía le quede tiempo. Además, 160 es 60% más
  ✅rápido, lo cual hace el modo asustado muy fácil (en el original es ~+5-10%). Los valores 100 y 160 están sueltos en el
  código: sácalos a constantes en Player.

  ✅5. Código muerto en ResetGame (Game.cs:316-317).
  El foreach ... g.TimeScared = 10f no hace nada, porque ResetActors() → Reset() → Revive() → SetNormal() ya lo asigna.
  Además usa 10 en lugar de MaxTimeScared. Bórralo.

  6. Limpieza menor en Ghost.cs
  - El parámetro dice lavel en lugar de level (:140).
  - Hay un ;; (:119).
  - Quedó la línea comentada //TimeScared = 10f; (:118).

  Siguen pendientes de la revisión anterior

  - 7. Vida extra: das una vida cada 10k, no solo a los 10k. Está bien si es a propósito.
  - Constructor de Ghost: todavía recibe outOfRoom y canUseDoor, y Game.cs:22-25 sigue pasando false, true.
  - Recursión: sigue en CheckToBeScatteCounter y CheckInScatteCounter. Se reemplaza con un ModeTimer y la tabla
    7/20/7/20/5/20/5/∞.
  - Typos: siguen igual (Scatte, EatedGhosts, Lifes).

  Lo que falta

  1. Tabla de tiempos de scatter/chase.
  2. High score guardado en un archivo.
  3. Fruta bonus a los 70 y 170 pellets.
  4. Mostrar los puntos al comer un fantasma, con un congelamiento corto.

  Orden sugerido: primero el ApplyLevel del punto 1, que deja limpias cuatro firmas y arregla lo del constructor. Luego
  bajar el tope de velocidad (punto 2). Después borra lo de los puntos 5 y 6.

IA de los fantasmas. En cada intersección, el fantasma elige la casilla vecina más cercana a un objetivo, y no puede dar media vuelta. El objetivo cambia según el fantasma:

- Blinky: la casilla del jugador.
- Pinky ('r'): 4 casillas delante del jugador.
- Inky ('i'): un vector calculado desde Blinky.
- Clyde ('c'): persigue al jugador, pero si está a menos de 8 casillas se va a su esquina.
