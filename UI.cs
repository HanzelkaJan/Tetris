using Raylib_cs;

namespace Tetris{
    class UI{
        public NamedBox UpcomingBlockBox{
            get; set;
        }
        public NamedBox ScoreBox{
            get; set;
        }
        public NamedBox GameBox{
            get; set;
        }
        public int ScorePosX{
            get; set;
        }
        public int ScorePosY{
            get; set;
        }
        public int UpcomingPosX{
            get; set;
        }
        public int UpcomingPosY{
            get; set;
        }
        public int WindowHeight{
            get; private set;
        }
        public int WindowWidth{
            get; private set;
        }
        public UI(int offsetX, int offsetY, int fontSize, Grid grid){
            int upcomingBoxWidth = grid.BlockSize*6;
            int upcomingBoxHeight = grid.BlockSize*6;
            this.UpcomingBlockBox = new NamedBox(offsetX, offsetY, upcomingBoxWidth, upcomingBoxHeight, "Upcoming Block", fontSize);
            setUpcomingBlockPosition(offsetX+upcomingBoxWidth/6, offsetY+upcomingBoxHeight/6);

            int scoreBoxPositionX = UpcomingBlockBox.PosX;
            int scoreBoxPositionY = UpcomingBlockBox.PosY+UpcomingBlockBox.Height+fontSize/2;
            int scoreBoxWidth = UpcomingBlockBox.Width;
            int scoreBoxHeight = fontSize*2;
            this.ScoreBox = new NamedBox(scoreBoxPositionX, scoreBoxPositionY, scoreBoxWidth, scoreBoxHeight, "Score ", fontSize);
            setScorePosition(scoreBoxPositionX+scoreBoxWidth/4, scoreBoxPositionY+scoreBoxHeight/4);

            int gamePositionX = UpcomingBlockBox.PosX+UpcomingBlockBox.Width+5;
            int gamePositionY = offsetY;
            int gameWidth = grid.Width*(grid.BlockSize+grid.BlockSpacing)+grid.BlockSpacing*4;
            int gameHeight = grid.Height*(grid.BlockSize + grid.BlockSpacing)+fontSize;
            this.GameBox = new NamedBox(gamePositionX, gamePositionY, gameWidth, gameHeight, "Tetris", fontSize);

            this.WindowWidth = gamePositionX + gameWidth + offsetX;
            //Safeguard in case game area ends up smaller than the info panel
            int gameBoxEnd = gamePositionY + gameHeight + offsetY;
            int scoreBoxEnd = scoreBoxPositionY + scoreBoxHeight + offsetY;
            this.WindowHeight = gameBoxEnd>scoreBoxEnd?gameBoxEnd:scoreBoxEnd;

            grid.PosX = UpcomingBlockBox.PosX+UpcomingBlockBox.Width+fontSize/2;
            grid.PosY = fontSize + 6;
        }
        public void setScorePosition(int posX, int posY){
            this.ScorePosX = posX;
            this.ScorePosY = posY;
        }
        public void setUpcomingBlockPosition(int posX, int posY){
            this.UpcomingPosX = posX;
            this.UpcomingPosY = posY;
        }
        public void DrawScore(int score, int fontSize){
            Raylib.DrawText(score.ToString("00000000"), ScorePosX, ScorePosY, fontSize, Color.Black);
        }
        public void DrawUpcomingBlock(Block block){
            block.Draw(UpcomingPosX, UpcomingPosY);
        }
    }
}