using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelDatalog", menuName = "Scriptable Objects/LevelDatalog")]
public class LevelDatalog : ScriptableObject
{
    [SerializeField] private List<LevelData> levels = new List<LevelData>();
    public List<LevelData> Levels => levels;
    public int Count => levels != null ? levels.Count : 0;



    public LevelData GetLevel(int index)
    {
        if (levels == null || index < 0 || index >= levels.Count)
        {
            return null;
        }
        return levels[index];
    }
}
