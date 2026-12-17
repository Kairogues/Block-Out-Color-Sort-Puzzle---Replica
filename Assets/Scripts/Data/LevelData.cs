using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelData", menuName = "Scriptable Objects/LevelData")]
public class LevelData : ScriptableObject
{
    [SerializeField] private string levelName = "Level 1";
    [SerializeField] private int width = 5;
    [SerializeField] private int height = 5;
    [SerializeField] private float timerSeconds = 120f;
    [SerializeField] private List<Vector2Int> walls = new List<Vector2Int>();
    [SerializeField] private List<BlockData> blocks = new List<BlockData>();
    [SerializeField] private List<GateData> gates = new List<GateData>();

    public string LevelName => levelName;
    public int Width => width;
    public int Height => height;
    public float TimerSeconds => timerSeconds;
    public List<Vector2Int> Walls => walls;
    public List<BlockData> Blocks => blocks;
    public List<GateData> Gates => gates;
}
