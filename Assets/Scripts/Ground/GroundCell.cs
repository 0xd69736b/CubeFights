using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GroundCell : MonoBehaviour
{
    private Transform cachedTr;
    public Vector3 WorldPos { get { return cachedTr.transform.position; } }
    public bool isEmpty;


    private void Awake()
    {
        cachedTr = transform;
    }

}

public struct CellAddress: IEqualityComparer<CellAddress>
{
    public int row;
    public int col;

    public bool Equals(CellAddress x, CellAddress y)
    {
        return x.col == y.col && x.row == y.col;
    }

    public int GetHashCode(CellAddress obj)
    {
        return (obj.col + obj.row).GetHashCode();
    }

    public override string ToString()
    {
        return string.Format("row: {0}; col: {1}", row, col);
    }
}

