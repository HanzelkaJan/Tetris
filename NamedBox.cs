using Raylib_cs;

namespace Tetris{
    class NamedBox{
        public int PosX{
            get; set;
        }
        public int PosY{
            get; set;
        }
        public string Name{
            get; set;
        }
        public int Width{
            get; set;
        }
        public int Height{
            get; set;
        }
        public int FontSize{
            get; set;
        }
        public NamedBox(int posX, int posY, int width, int height, string name, int fontSize){
            this.PosX = posX;
            this.PosY = posY;
            this.Width = width;
            this.Height = height;
            this.Name = name;
            this.FontSize = fontSize;
        }
        public void Draw(){
        Raylib.DrawRectangle(PosX,PosY,Width,Height,Color.Black);
        Raylib.DrawRectangle(PosX+1,PosY+1,Width-2,Height-2,Color.White);
        Raylib.DrawRectangle(PosX+5,PosY,(int)(Name.Length*(FontSize/1.75)),(FontSize/2)+1,Color.White);
        Raylib.DrawText(Name, PosX+7, PosY-(FontSize/2), FontSize, Color.Black);
    }
    }
}