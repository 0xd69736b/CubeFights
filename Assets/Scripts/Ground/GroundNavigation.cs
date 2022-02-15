using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GroundNavigation
{
    private GroundContainer groundContainer;
    private int[,] groundMatrix;
    private int rows, cols;
    private int totalCells;
    private Dictionary<int, CellAddress> charactersLocations;
    private const int EMPTY_CELL = -1;

    public GroundNavigation(GroundContainer groundContainer)
    {
        this.groundContainer = groundContainer;
        charactersLocations = new Dictionary<int, CellAddress>();
    }

    public void SetGroundDimensions(int cellRows, int cellCols)
    {
        groundMatrix = new int[cellRows, cellCols];
        rows = cellRows;
        cols = cellCols;
        totalCells = rows * cols;
        //InitializeGroundMatrix(ref groundMatrix, cellRows, cellCols);
    }

    public void LocatePlayers(ref CellAddress char1, int char1Id, ref CellAddress char2, int char2Id)
    {
        if(!charactersLocations.ContainsKey(char1Id))
        {
            charactersLocations.Add(char1Id, new CellAddress { row = 0, col = 0 });
        }

        if (!charactersLocations.ContainsKey(char2Id))
        {
            charactersLocations.Add(char2Id, new CellAddress { row = 0, col = 0 });
        }


        PlacePlayer(ref char1, char1Id);
        PlacePlayer(ref char2, char2Id);
    }



    public void MovePlayer(ref CellAddress address, int charId)
    {
        groundMatrix[charactersLocations[charId].row, charactersLocations[charId].col] = 0;
        PlacePlayer(ref address, charId);
        
    }

    private void ChangeCharLocation(ref CellAddress address, int charId)
    {
        CellAddress cellAddress = charactersLocations[charId];
        cellAddress.row = address.row;
        cellAddress.col = address.col;
        charactersLocations[charId] = cellAddress;
    }

    private void PlacePlayer(ref CellAddress address, int charId)
    {
        ChangeCharLocation(ref address, charId);
        groundMatrix[charactersLocations[charId].row, charactersLocations[charId].col] = 1;
    }

    public bool CheckNeighborCellsForEnemy(ref CellAddress cell, ref CellAddress nonEmptyCell)
    {
        for(int i = cell.row - 1; i < cell.row + 2; ++i)
        {
            if (i < 0 || i >= rows)
                continue;

            for(int j = cell.col - 1; j < cell.col + 2; ++j)
            {
                if(j < 0 || j >= cols)
                {
                    continue;
                }

                if (i == cell.row && j == cell.col)
                    continue;
                
                if(groundMatrix[i, j] == 1)
                {
                    nonEmptyCell.row = i;
                    nonEmptyCell.col = j;
                    return true;
                }
            }

        }

        return false;
    }

    private void InitializeMatrix(ref int[,] matrix, int rows, int cols, int value)
    {
        for (int i = 0; i < rows; ++i)
        {
            for (int j = 0; j < cols; ++j)
            {
                matrix[i, j] = value;
            }
        }
    }

    private int[,] SendWave(ref CellAddress origin, ref CellAddress destination)
    {
        int[,] localGround = new int[rows, cols];

        InitializeMatrix(ref localGround, rows, cols, EMPTY_CELL);

        int step = 0;
        localGround[origin.row, origin.col] = 0;

        bool waveFinished = false;

        while (!waveFinished)
        {
            waveFinished = true;
            for(int i = 0; i < rows ; ++i)
            {
                for(int j = 0; j < cols ; ++j)
                {
                    if(localGround[i,j] == step)
                    {

                        for(int k = i - 1; k < i + 2; ++k)
                        {
                            //skip loop, as conunter out of bounds
                            if(k < 0 || k >= rows)
                            {
                                continue;
                            }

                            for(int l = j - 1; l < j + 2; ++l)
                            {
                                //skip loop, as conunter out of bounds
                                if (l < 0 || l >= cols)
                                {
                                    continue;
                                }

                                if (localGround[k, l] == -1)
                                {
                                    waveFinished = false;
                                    localGround[k, l] = step + 1;
                                }
                            }
                        }
                    }
                }
            }

            ++step;

            if((localGround[destination.row, destination.col] > 0 ) || step > totalCells)
            {
                waveFinished = true;
            }
        }
        return localGround;
    }



    public Vector3 FindNextPosition(ref CellAddress origin, ref CellAddress destination)
    {
        int row = origin.row;
        int col = origin.col;

        int[,] mappedGround = SendWave(ref origin, ref destination);

        if (mappedGround[destination.row, destination.col] == 0)
        {
            return groundContainer.GetCellPosition(row, col);
        }

        CellAddress orig = destination;
        CellAddress bestCell = new CellAddress { row = -1, col = -1 };

        int pathlength = mappedGround[destination.row, destination.col];

        //Debug.LogFormat("Origin: {0}; Destination: {1}", origin.ToString(), destination.ToString());
        //Debug.LogFormat("Path length: {0}", pathlength);
        //PrintMatrix(ref mappedGround, rows, cols);
        //Debug.Break();

        while (pathlength > 0)
        {
            --pathlength;
            FindBestNeighbor(ref mappedGround, ref orig, ref bestCell, ref origin, pathlength);
            row = orig.row;
            col = orig.col;
            orig = bestCell;
        }

        origin.row = row;
        origin.col = col;
        return groundContainer.GetCellPosition(row, col);
    }

    public Vector3 GetCellPosition(int row, int col)
    {
        return groundContainer.GetCellPosition(row, col);
    }

    private void FindBestNeighbor(ref int[,] mappedGround, ref CellAddress origin, ref CellAddress bestFound, ref CellAddress dest, int lookFor)
    {
        int minDistRow = int.MaxValue;
        int minDistCol = int.MaxValue;
        //int minDist = int.MaxValue;

        for (int i = origin.row - 1; i < origin.row + 2; ++i)
        {
            if(i < 0 || i >= rows)
            {
                continue;
            }

            for(int j = origin.col - 1; j < origin.col + 2; ++j)
            {
                if(j < 0 || j >= cols)
                {
                    continue;
                }

                if(mappedGround[i, j] == lookFor)
                {
                    int rowDiff = System.Math.Abs(dest.row - i);
                    int colDiff = System.Math.Abs(dest.col - j);
                    if ((minDistRow >= rowDiff && minDistCol > colDiff) || (minDistRow > rowDiff && minDistCol >= colDiff))
                    {
                        minDistRow = rowDiff;
                        minDistCol = colDiff;
                        bestFound.row = i;
                        bestFound.col = j;
                    }

                    //Vector2Int cPoint = new Vector2Int(i, j);
                    //Vector2Int dPoint = new Vector2Int(dest.row, dest.col);
                    //int dist = (dPoint - cPoint).sqrMagnitude;
                    //if(dist < minDist)
                    //{
                    //    bestFound.row = i;
                    //    bestFound.col = j;
                    //    minDist = dist;
                    //}

                    //bestFound.row = i;
                    //bestFound.col = j;
                    //return;
                }
            }
        }
    }


    private void PrintMatrix(ref int[,] matrix, int rows, int cols)
    {
        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        for(int i = 0; i < rows; ++i)
        {
            sb.Append("|");
            for (int j = 0; j < cols; ++j)
            {
                sb.AppendFormat(" {0} |", matrix[i, j].ToString("D2"));
            }
            sb.AppendLine();
        }

        Debug.LogWarning(sb.ToString());
    }
    
}
