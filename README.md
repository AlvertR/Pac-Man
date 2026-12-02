# Pac-Man

 Bugs nuevos

 ✅ 1. Los ojos (fantasma muerto) se convierten en un fantasma que mata y va a 200 de velocidad (Game.cs:323).
  La condición es g.Status != GhostStatus.scared, y eso incluye a los dead. Si comes un fantasma y en ese momento
  empieza el scatter:
  - El fantasma pasa a scatter con Speed = EyeSpeed (200) y CanUseDoor = true.
  - Se dibuja completo, te mata al tocarte y se va a su esquina sin volver a la casa.

  Arreglo: if (g.Status == GhostStatus.normal).

  👍2. Los fantasmas que se vuelven normal durante el scatter persiguen en vez de ir a su esquina.
  El modo global no se guarda en ningún lado. Solo se aplica en el frame en que cambia. Por eso, durante los 5 s de
  scatter:
  - un fantasma que termina scared (CheckScaredCounter → SetNormal),
  - uno que revive en la casa (Revive → SetNormal),
  - y los que salen de la casa después de morir tú (Reset → SetNormal)

  quedan en normal, o sea persiguiendo, aunque el modo sea scatter. Esto es justo lo de "separar modo y estado" que
  estaba en Mejoras. Arreglo: guarda un GhostMode CurrentMode en Game. En MoveGhost, si el fantasma está normal y
  CurrentMode == Scatter, usa como objetivo ScatterCorner. Así ya no necesitas GhostStatus.scatter.

  👍3. Los timers de scatter no se reinician (NextLevel, ResetGame, ResetPositions).
  Si mueres o pasas de nivel a la mitad de un ciclo, el siguiente arranca con el tiempo que sobró. Por ejemplo, puedes
  empezar un nivel con scatter a los 0.5 s, o con los 5 s de scatter perdidos porque los fantasmas ya se reiniciaron a
  normal. Pon TimeToScatter = 10f; TimeInScatter = 5f; en los tres métodos. Esto se resuelve solo si haces el
  ResetActors() de Mejoras.

  👍4. La reversa al salir de scatter puede dejar a un fantasma atorado (Game.cs:346).
  Aquí haces GetReverse pero no invalidas LastCell, cosa que SetScatter y SetScared sí hacen. Supón que el fantasma está
  en el centro de una intersección y ya decidió (LastCell == celda actual), y la reversa apunta a una pared:
  - Move lo deja pegado en la celda (Entity.cs:143).
  - ChooseDirection sale temprano porque isLastCell es verdadero.

  Se queda quieto hasta el siguiente power pellet. Es raro que pase, pero cuando pasa se nota. Arreglo: el Reverse() que
  ya estaba en Mejoras (reversa + LastCell = -1), y úsalo en los tres lugares.

  👍5. (Menor) El timer de scatter sigue corriendo mientras los fantasmas están asustados.
  En el original se pausa durante el modo frightened. Además, en el frame en que comes un power pellet el timer no
  avanza (else en Game.cs:181). No hace daño, pero no es intencional. Lo más simple es avanzar el timer solo si ningún
  fantasma está scared.

  Mejoras (siguen pendientes)

  - Código comentado en Ghost.cs: quita los bloques //TimeInScatter, //CheckInScatteCounter y demás (líneas 29-30,
    41-42, 111, 120, 178-206, 274, 283-284). Para eso tienes git.
  - Recursión en CheckToBeScatteCounter/CheckInScatteCounter: se llaman a sí mismas para aplicar el cambio. Funciona,
    pero es raro de leer. Con el CurrentMode + una tabla de tiempos queda un solo método:
  ModeTimer -= DeltaTime;
  if (ModeTimer <= 0) { CurrentMode = Toggle(CurrentMode); ModeTimer = NextDuration(); ReverseNormalGhosts(); }
  👍- ResetActors(): sigue duplicado en tres métodos, y ahí van a vivir también los timers del bug 3.
  ⚠️- Detalles que siguen igual: var change sin usar (Ghost.cs:163), typos Scatte, EatedGhosts, setScared y "Pack-Man"
    (Game.cs:74). ResetGame no reinicia EatedGhosts.
 ✅ - Parámetros de Reset()/constructor: outOfRoom/canUseDoor siguen sin hacer falta.

  Lo que falta

  1. Nivel y dificultad: un contador Level en pantalla, y que con cada nivel suba la velocidad y baje TimeScared.
  2. Tabla de tiempos de scatter/chase: 7/20/7/20/5/20/5/∞ en vez de 5/10 fijo y para siempre.
  3. Vida extra a los 10,000 puntos y high score.
  4. Fruta bonus a los 70 y 170 pellets.
  5. Puntos al comer un fantasma (200/400/…) con un congelamiento corto.
  6. (Opcional) Input durante Ready.

  Orden sugerido: primero el bug 1 (una línea, y se nota mucho en el juego). Luego el CurrentMode, que resuelve los bugs
  2 y 5. Después ResetActors() + Reverse(), que resuelven los bugs 3 y 4.

IA de los fantasmas. En cada intersección, el fantasma elige la casilla vecina más cercana a un objetivo, y no puede dar media vuelta. El objetivo cambia según el fantasma: 
- Blinky: la casilla del jugador. 
- Pinky ('r'): 4 casillas delante del jugador. 
- Inky ('i'): un vector calculado desde Blinky. 
- Clyde ('c'): persigue al jugador, pero si está a menos de 8 casillas se va a su esquina.
