using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameStatus
{
    Ready = 0,
    Playing = 1,
    Won = 2,
    Lost = 3
}

public class Game : MonoBehaviour
{
    public event Action<int, Vector2Int, Vector2Int> BlockMoved;
    public event Action<int, int, Vector2Int> BlockExited;
    public event Action<float> TimerChanged;
    public event Action Reset;
    public event Action<GameStatus> StatusChanged;

    public GameState GameState;
    public LevelData LevelData;
    public GameStatus Status { get; private set; }
    public float RemainingSeconds { get; private set; }



    public void Initialize(LevelData level)
    {
        if (level == null)
        {
            throw new ArgumentNullException(nameof(level));
        }

        GameState = new GameState(level);
        RemainingSeconds = Math.Max(0f, level.TimerSeconds);
        Status = GameStatus.Ready;
    }
}