// Services/ArrayRandomizerService.cs
public class ArrayRandomizerService
{
    private readonly Random _random = new();

    public (int [,] Tiles, int MineNumber) Randomize( int rows, int cols, int min, int max)
    {
        var array = new int[rows, cols];
        double mines = Math.Round(rows * cols * 0.30);
        int isMine;
        int mineCount = 0;
        for (int i = 0; i < rows; i++){
            for (int j = 0; j < cols; j++){
                // array[i, j] = _random.Next(2) == 0 ? -1 : 0;
                // isMine = _random.Next(2) == 0 ? -1 : 0;
                isMine = _random.Next(min,max);
                if (isMine <= 20 && mineCount < mines)
                {
                    array[i, j] = -1;
                    mineCount++;
                }
                else
                {
                    array[i, j] = 0;
                }
            }
        }
        // minenumber = mineCount;
        return (array, mineCount);
    }
}