using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GroundSquare : MonoBehaviour
{

    [SerializeField]
    private List<GroundCell> groundCells;

    public Vector3 GetCellPosition(int index)
    {
        return groundCells[index].WorldPos;
    }

    public void PlaceOnCell(int index)
    {
        groundCells[index].isEmpty = false;
    }

    public void RemoveFromCell(int index)
    {
        groundCells[index].isEmpty = true;
    }

    
}
