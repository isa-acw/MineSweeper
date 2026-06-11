public class MineProximityService
{
    public void MineProximity(int[,] tiles, int rows, int cols)
    {
        // tiles[0, 0] = 1;
        int adjMines = 0;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (tiles[i,j] == -1)
                {
                    continue;
                }

                if (i - 1 >= 0 && i - 1  < rows && j - 1 >= 0 && j - 1 < cols)
                {
                    if (tiles[i-1,j-1] == -1)
                    {
                        adjMines++;
                    }
                }

                if (i - 1 >= 0 && i - 1  < rows && j + 1 >= 0 && j + 1 < cols)
                {
                    if (tiles[i-1,j+1] == -1)
                    {
                        adjMines++;
                    }
                }

                if (i + 1 >= 0 && i + 1  < rows && j - 1 >= 0 && j - 1 < cols)
                {
                    if (tiles[i+1,j-1] == -1)
                    {
                        adjMines++;
                    }
                }

                if (i + 1 >= 0 && i + 1  < rows && j + 1 >= 0 && j + 1 < cols)
                {
                    if (tiles[i+1,j+1] == -1)
                    {
                        adjMines++;
                    }
                }

                if (i>= 0 && i < rows && j - 1 >= 0 && j - 1 < cols)
                {
                    if (tiles[i,j-1] == -1)
                    {
                        adjMines++;
                    }
                }

                if (i >= 0 && i < rows && j + 1 >= 0 && j + 1 < cols)
                {
                    if (tiles[i,j+1] == -1)
                    {
                        adjMines++;
                    }
                }

                if (i - 1 >= 0 && i - 1  < rows && j >= 0 && j < cols)
                {
                    if (tiles[i-1,j] == -1)
                    {
                        adjMines++;
                    }
                }

                if (i + 1 >= 0 && i + 1  < rows && j >= 0 && j < cols)
                {
                    if (tiles[i+1,j] == -1)
                    {
                        adjMines++;
                    }
                }

                tiles[i,j] = adjMines;
                adjMines = 0;

            }
        }
    }
}