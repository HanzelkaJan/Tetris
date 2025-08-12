using System.Transactions;
using Raylib_cs;

namespace Tetris;

class Game{
    // STAThread is required if you deploy using NativeAOT on Windows - See https://github.com/raylib-cs/raylib-cs/issues/301
    [STAThread]
    public static void Main(){
        int CORNER_OFFSET_X = 10;
        int CORNER_OFFSET_Y = 10;
        int BLOCK_SIZE = 30;
        int GRID_WIDTH = 6;
        int GRID_LENGTH = 20;
        int FONT_SIZE = (int)(BLOCK_SIZE/1.5);
        double STARTING_INTERVAL = 0.5;

        Grid grid = new Grid(0, 0, GRID_WIDTH, GRID_LENGTH, BLOCK_SIZE);
        UI ui = new UI(CORNER_OFFSET_X, CORNER_OFFSET_Y, FONT_SIZE, grid);
        Raylib.InitWindow(ui.WindowWidth, ui.WindowHeight, "Tetris");
        GameController gc = new GameController(grid, STARTING_INTERVAL);
        
        while (!Raylib.WindowShouldClose()){
            Raylib.BeginDrawing();
            if(!gc.GameOver){
                Raylib.ClearBackground(Color.White);

                gc.HandleInput();
                if(gc.ShouldMove()){
                    if(!gc.CurrentBlock.MoveDown(grid)){
                        gc.ClearRows();
                        gc.GenerateNextBlock();
                    }
                }
                
                ui.UpcomingBlockBox.Draw();
                ui.ScoreBox.Draw();
                ui.GameBox.Draw();
                grid.Draw();
                gc.CurrentBlock.Draw();
                ui.DrawUpcomingBlock(gc.UpcomingBlock);
                ui.DrawScore(gc.Score, FONT_SIZE);
            }else{
                Raylib.DrawText("GAME OVER", ui.WindowWidth/4, ui.WindowHeight/2, FONT_SIZE*2, Color.Red);
            }
            Raylib.EndDrawing();
        }
        Raylib.CloseWindow();
    }
    
}