using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ColorPalette", menuName = "Scriptable Objects/Color Palette")]
public class ColorPalette : ScriptableObject
{
    public static readonly Color DefaultBoardFloorColor = new Color(0.12f, 0.14f, 0.18f, 1f);
    public static readonly Color DefaultCellSurfaceColor = new Color(0.16f, 0.19f, 0.24f, 1f);
    public static readonly Color DefaultWallColor = new Color(0.32f, 0.36f, 0.44f, 1f);
    public static readonly Color DefaultGateArrowColor = new Color(0.98f, 0.98f, 0.98f, 1f);
    private static readonly Color[] DefaultBlockColors =
    {
        new Color(0.92f, 0.25f, 0.25f, 1f), // Red
        new Color(0.20f, 0.52f, 0.96f, 1f), // Blue
        new Color(0.20f, 0.78f, 0.40f, 1f), // Green
        new Color(0.96f, 0.80f, 0.18f, 1f), // Yellow
        new Color(0.62f, 0.32f, 0.90f, 1f), // Purple
        new Color(0.96f, 0.52f, 0.16f, 1f), // Orange
        new Color(0.16f, 0.82f, 0.88f, 1f), // Cyan
        new Color(0.95f, 0.40f, 0.70f, 1f)  // Pink
    };

    [SerializeField] private Dictionary<BlockColor, Color> colorDictionary = CreateDefaultColorDictionary();
    [SerializeField] private Color boardFloorColor = DefaultBoardFloorColor;
    [SerializeField] private Color cellSurfaceColor = DefaultCellSurfaceColor;
    [SerializeField] private Color wallColor = DefaultWallColor;
    [SerializeField] private Color gateArrowColor = DefaultGateArrowColor;
    
    public Dictionary<BlockColor, Color> ColorDictionary => colorDictionary;
    public Color BoardFloorColor => boardFloorColor;
    public Color CellSurfaceColor => cellSurfaceColor;
    public Color WallColor => wallColor;
    public Color GateArrowColor => gateArrowColor;



    public Color GetColor(BlockColor blockColor)
    {
        if (colorDictionary != null && colorDictionary.TryGetValue(blockColor, out Color color))
        {
            return color;
        }

        return GetFallbackColor(blockColor);
    }


    public static Color GetFallbackColor(BlockColor blockColor)
    {
        int index = (int)blockColor;
        if (index >= 0 && index < DefaultBlockColors.Length)
        {
            return DefaultBlockColors[index];
        }

        return Color.white;
    }


    private static Dictionary<BlockColor, Color> CreateDefaultColorDictionary()
    {
        Dictionary<BlockColor, Color> dictionary = new Dictionary<BlockColor, Color>(DefaultBlockColors.Length);
        for (int i = 0; i < DefaultBlockColors.Length; i++)
        {
            dictionary.Add((BlockColor)i, DefaultBlockColors[i]);
        }

        return dictionary;
    }
}