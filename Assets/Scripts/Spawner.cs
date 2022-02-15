public class Spawner
{

    private static int colsRange = 3, rowsRange = 3;

    public static void GetSpawnCells(int groundCols, int groundRows, ref CellAddress[] addresses)
    {
        //Row - 0, col - 1
        int rowOrCol = UnityEngine.Random.Range(0, 2);

        int rowC1 = 0;
        int rowC2 = 0;
        int colC1 = 0;
        int colC2 = 0;

        //rows
        if (rowOrCol == 0)
        {
            rowC1 = UnityEngine.Random.Range(0, rowsRange);
            rowC2 = UnityEngine.Random.Range(groundRows - rowsRange - 1, groundRows - 1);
            colC1 = UnityEngine.Random.Range(0, groundCols);
            colC2 = UnityEngine.Random.Range(0, groundCols);
        }
        //columns
        else
        {
            rowC1 = UnityEngine.Random.Range(0, groundRows);
            rowC2 = UnityEngine.Random.Range(0, groundRows);
            colC1 = UnityEngine.Random.Range(0, colsRange);
            colC2 = UnityEngine.Random.Range(groundCols - colsRange - 1, groundCols - 1);
        }

        addresses[0].row = rowC1;
        addresses[0].col = colC1;
        addresses[1].row = rowC2;
        addresses[1].col = colC2;
    }

}
