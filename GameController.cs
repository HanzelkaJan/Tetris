using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Numerics;
using Raylib_cs;

namespace Tetris{
    class GameController{
        private double interval;
        public double Interval{ 
            get { return interval; }
            set { this.interval = value>0.1?value:0.1; }
        }
        public Block CurrentBlock{
            get; set;
        }
        public Block UpcomingBlock{
            get; set;
        }
        public Grid Grid{
            get; set;
        }
        public int Score{
            get; set;
        }
        private double MovementTimer{
            get; set;
        }
        public bool GameOver{
            get; set;
        } = false;
        public GameController(Grid grid, double interval, int score = 0){
            this.Grid = grid;
            this.Interval = interval;
            this.Score = score;
            this.MovementTimer = Raylib.GetTime();
            GenerateBlocks();
        }
        public GameController(Grid grid, double interval, Block currentBlock, Block upcomingBlock, int score = 0){
            this.Grid = grid;
            this.Interval = interval;
            this.CurrentBlock = currentBlock;
            this.UpcomingBlock = upcomingBlock;
            this.Score = score;
            this.MovementTimer = Raylib.GetTime();
        }
        public void HandleInput(){
            if(Raylib.IsKeyPressed(KeyboardKey.Left)){
                CurrentBlock.MoveLeft(Grid);
            }
            if(Raylib.IsKeyPressed(KeyboardKey.Right)){
                CurrentBlock.MoveRight(Grid);
            }
            if(Raylib.IsKeyPressed(KeyboardKey.Down)){
                Interval -= 0.4;
            }
            if(Raylib.IsKeyReleased(KeyboardKey.Down)){
                Interval += 0.4;
            }
            if(Raylib.IsKeyPressed(KeyboardKey.Up)){
                CurrentBlock.RotateChecked(Grid);
            }
        }
        public void GenerateNextBlock(){
            if(UpcomingBlock.CanGenerate(Grid)){
                Random rand = new Random();
                CurrentBlock.Shape = UpcomingBlock.Shape;
                CurrentBlock.PosX = Grid.PosX;
                CurrentBlock.PosY = Grid.PosY;
                CurrentBlock.GridPosX = 0;
                CurrentBlock.GridPosY = 0;
                UpcomingBlock = new Block(0, 0, Grid.BlockSize, (Block.ShapeType)rand.Next(7)+1);
            }else{
                GameOver = true;
            }
        }
        public void ClearRows(){
            int combo = 2;
            foreach(int row in GetFullRows()){
                Grid.ClearRow(row);
                Score += 1*combo;
                combo *= combo;
            }
        }
        public List<int> GetFullRows(){
            List<int> fullRows = new List<int>();
            for (int i = 0; i < Grid.Contents.GetLength(0); i++){
                bool full = true;
                for (int j = 0; j < Grid.Contents.GetLength(1); j++){
                        if(Grid.Contents[i,j]==0){
                            full = false;
                            break;
                        }
                }
                if(full)
                    fullRows.Add(i);
            }
            return fullRows;
        }
        public void GenerateBlocks(){
            Random rand = new Random();
            UpcomingBlock = new Block(0, 0, Grid.BlockSize, (Block.ShapeType)rand.Next(7)+1);
            CurrentBlock = new Block(Grid.PosX, Grid.PosY, Grid.BlockSize, (Block.ShapeType)rand.Next(7)+1);
        }

        public bool ShouldMove(){
            double currentTime = Raylib.GetTime();
            if(currentTime - MovementTimer >= Interval){
                MovementTimer = currentTime;
                return true;
            }
            return false;
        }
    }
}