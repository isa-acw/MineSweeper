using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Common;
using System.Reflection;
using System.Reflection.Metadata;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace MineSweeper.Pages;

public class IndexModel : PageModel
{
    private readonly ArrayRandomizerService _randomizerService;
    private readonly MineProximityService _proximityService;
    // public List<Board> Board { get; set; }

    public Board Board {get; set;}

    public IndexModel(ArrayRandomizerService randomizerService, MineProximityService proximityService)
    {
        _randomizerService = randomizerService;
        _proximityService = proximityService;
    }

    public void OnGet()
    {
        Board = new Board();
        Board.Id = 1;
        Board.Title = "First Post";
        Board.Content = "This is the first blog post.";
        Board.CreatedAt = DateTime.Now;
        (Board.Tiles, Board.MineNumber) = _randomizerService.Randomize(rows: 4, cols: 4, min: 0, max: 100);
        // _randomizerService.Randomize(Board.Tiles, Board.MineNumber, rows: 10, cols: 20, min: 0, max: 100);
        _proximityService.MineProximity(Board.Tiles, rows: 4, cols: 4);
        // _proximityService.MineProximity(Board, rows: 4, cols: 4);
        // Board = new List<Board>
        // {
        //     // new Board { Id = 1, Title = "First Post", Content = "This is the first blog post.", CreatedAt = DateTime.Now , Tiles = {{1,0,0},{0,1,0},{0,0,1}}},
        //     // new Board { Id = 2, Title = "Second Post", Content = "This is the second blog post.", CreatedAt = DateTime.Now, Tiles = {{0,0,0},{0,1,1},{0,0,1}}}
        //     new Board { Id = 1, Title = "First Post", Content = "This is the first blog post.", CreatedAt = DateTime.Now, Tiles = _randomizerService.Randomize(rows: 4, cols: 4, min: -1, max: 0)}},
        //     new Board { Id = 2, Title = "Second Post", Content = "This is the second blog post.", CreatedAt = DateTime.Now, Tiles = new int[3,3] {{0,0,0},{0,-1,-1},{0,0,-1}}}
        // };
    }
}
