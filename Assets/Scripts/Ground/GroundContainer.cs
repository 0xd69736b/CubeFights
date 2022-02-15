using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GroundContainer : MonoBehaviour
{
    [SerializeField]
    private GroundSquare squarePrefab;
    [SerializeField]
    private Transform root;

    private int cols, rows, totalSquares, halfSquareSize;

    private List<GroundSquare> groundSquares;

    private Vector3 prevPos;
    private int squareSize;
    private int squareCellsCnt;
    private Vector3 spaceVector = new Vector3(0.05f, 0, 0.05f);

    public void Init(int squareSize)
    {
        this.squareSize = squareSize;
        halfSquareSize = squareSize / 2;
        squareCellsCnt = squareSize * squareSize;
        groundSquares = new List<GroundSquare>();
    }

    public void SetupGround(int rows, int cols)
    {
        this.rows = rows;
        this.cols = cols;
        totalSquares = rows * cols;
        prevPos = Vector3.zero;

        for(int i = 0; i < rows; ++i)
        {
            for (int j = 0; j < cols; ++j)
            {
                GroundSquare square = Create(squarePrefab, root);
                square.transform.localPosition = GetNextPos(i, j);
                groundSquares.Add(square);
            }
        }
    }

    public void CleanGround()
    {
        for(int i = 0; i < groundSquares.Count; ++i)
        {
            Destroy(groundSquares[i].gameObject);
        }
        groundSquares.Clear();
    }
    
    private GroundSquare Create(GroundSquare prefab, Transform parent)
    {
        return Instantiate(prefab, parent, false);
    }

    private Vector3 GetNextPos(int row, int col)
    {
        Vector3 newPos = Vector3.right * col * squareSize + Vector3.back * row * squareSize + spaceVector;
        return newPos;
    }

    public Vector3 GetCellPosition(int row, int col)
    {
        int sqRow = row / squareSize;
        int sqCol = col / squareSize;
        int sqIndex = sqRow * cols + sqCol;

        int inRow = row % squareSize;
        int inCol = col % squareSize;
        int inCell = inRow * squareSize + inCol;


        return groundSquares[sqIndex].GetCellPosition(inCell);
    }

    public Vector3 GetGroundCenter()
    {
        int halfRows = rows * halfSquareSize;
        int halfCols = cols * halfSquareSize;

        Vector3 center = new Vector3(halfRows, 0, -halfCols);

        Debug.LogFormat("Center point: {0}", center);

        return center;
    }

    
}
