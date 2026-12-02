namespace Pac_Man
{
    public enum CellType
    {
        Wall,
        Path,
        Pellet,
        PowerPellet,
        Door,
        Bridge,
    }

    public enum Direction
    {
        Up,
        Down,
        Left,
        Right,
        None,
    }

    public enum GameStatus
    {
        Start,
        Playing,
        Paused,
        DeadPlayer,
        Ready,
        NextLevel,
        GameOver,
        End,
    }

    public enum GhostStatus
    {
        normal,
        scared,
        //scatter,
        dead,
    }

    public enum GhostMode
    {
        scatter,
        normal
    }
}
