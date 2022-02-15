using UnityEditor;
using UnityEngine;


[CreateAssetMenu(fileName = "GameSettings", menuName = "Game/GameSettings")]
public class GameSettings: ScriptableObject
{
    /// <summary>
    /// min(x) and max(y) damage range
    /// </summary>
    public Vector2Int damage;

    /// <summary>
    /// min(x) and max(y) health range
    /// </summary>
    public Vector2Int hp;

    public Color[] charColors;

    public Vector3 eyesightRange;

    public int roundLength;
    public float gameoverMsgShowLength;
    public int squareSize;
    public Vector2Int squareRowsRange, squareColsRange;

}

