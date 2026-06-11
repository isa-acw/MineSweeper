using System;

public class Board
{
    public int Id {get; set;}
    public string Title {get; set;}
    public string Content {get; set;}
    public DateTime CreatedAt {get; set;} = DateTime.Now;

    public int MineNumber {get; set;} = 0;
    public int[,] Tiles {get; set;} = new int[3,3];
}