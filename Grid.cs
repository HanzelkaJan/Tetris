using System.ComponentModel.DataAnnotations;
using System.Net.Mime;
using Raylib_cs;

namespace Tetris{
    class Grid{
        public int Height{
            get; set;
        }
        public int Width{
            get; set;
        }
        public int[,] Contents{
            get; set;
        }
        public int BlockSize{
            get; set;
        } = 10;
        public int BlockSpacing{
            get; set;
        } = 2;
        public int PosX{
            get; set;
        }
        public int PosY{
            get; set;
        }
        public Color[] ColorScheme{
            get; set;
        } = {Color.Black, Color.SkyBlue, Color.Blue , Color.Orange, Color.Yellow, Color.Red, Color.Green, Color.Purple};
        public Grid(int posX, int posY, int width, int height, int blockSize = 10, int blockSpacing = 2){
            this.PosX = posX;
            this.PosY = posY;
            this.Height = height;
            this.Width = width;
            this.BlockSize = blockSize;
            this.BlockSpacing = blockSpacing;
            this.Contents = new int[Height,Width];
            for(int i=0;i<Height;i++){
                for(int j=0;j<Width;j++){
                    this.Contents[i,j] = 0;
                }
            }
        }
        public void Draw(){
            for(int i=0;i<Height;i++){
                for(int j=0;j<Width;j++){
                    Raylib.DrawRectangle(PosX+j*BlockSize+j*BlockSpacing, PosY+i*BlockSize+i*BlockSpacing, BlockSize, BlockSize, ColorScheme[Contents[i,j]]);
                }
            }
        }
        public void ClearRow(int row){
            for (int i = 0; i < Contents.GetLength(1); i++){
                Contents[row, i] = 0;
            }
            ShiftDownwardsTo(row);
        }
        public void ShiftDownwardsTo(int row){
            for (int i = row; i > 0 ; i--){
                for (int j = 0; j < Contents.GetLength(1); j++){
                    Contents[i, j] = Contents[i-1,j];
                }
            }
        }
    }
}