using System.Security.Cryptography;
using Raylib_cs;

namespace Tetris{
    class Block{
        public int PosX{
            get; set;
        }
        public int PosY{
            get; set;
        }
        public int GridPosX{
            get; set;
        }
        public int GridPosY{
            get; set;
        }
        public byte[,] Shape{
            get; set;
        }
        public int BlockSize{
            get; set;
        } = 10;
        public int BlockSpacing{
            get; set;
        } = 2;
        public Color[] ColorScheme{
            get; set;
        } = {Color.Black, Color.SkyBlue, Color.Blue , Color.Orange, Color.Yellow, Color.Red, Color.Green, Color.Purple};
        public Block(int posX, int posY, ShapeType shapeType, byte rotation = 0){
            this.PosX = posX;
            this.PosY = posY;
            this.Shape = GetShape(shapeType);
            Rotate(rotation);
        }
        public Block(int posX, int posY, int blockSize, ShapeType shapeType, byte rotation = 0){
            this.PosX = posX;
            this.PosY = posY;
            this.BlockSize = blockSize;
            this.Shape = GetShape(shapeType);
            Rotate(rotation);
        }
        public enum ShapeType{
            None,
            IBlock,
            JBlock,
            LBlock,
            OBlock,
            SBlock,
            ZBlock,
            TBlock
        }

        public void Rotate(int rotations = 1){
            byte[,] temp = (byte[,])Shape.Clone();
            for(int k=0;k<rotations%4;k++){
                for(int i=0;i<4;i++){
                    for(int j=0;j<4;j++){
                        temp[i,j] = Shape[3-j,i];
                    }
                }
                Shape = (byte[,])temp.Clone();
            }
        }
        public void RotateChecked(Grid grid){
            byte[,] temp = (byte[,])Shape.Clone();
            for(int i=0;i<4;i++){
                for(int j=0;j<4;j++){
                    temp[i,j] = Shape[3-j,i];
                }
            }
            if(CanPlace(temp, grid))
                Shape = (byte[,])temp.Clone();
        }

        public byte[,] GetShape(ShapeType shapeType){
            byte[][,] form = {
                new byte[,]{
                    {0,0,0,0},
                    {0,0,0,0},
                    {0,0,0,0},
                    {0,0,0,0}
                },
                new byte[,]{
                    {1,0,0,0},
                    {1,0,0,0},
                    {1,0,0,0},
                    {1,0,0,0}
                },
                new byte[,]{
                    {0,2,0,0},
                    {0,2,0,0},
                    {2,2,0,0},
                    {0,0,0,0}
                },
                new byte[,]{
                    {3,0,0,0},
                    {3,0,0,0},
                    {3,3,0,0},
                    {0,0,0,0}
                },
                new byte[,]{
                    {4,4,0,0},
                    {4,4,0,0},
                    {0,0,0,0},
                    {0,0,0,0}
                },
                new byte[,]{
                    {0,5,5,0},
                    {5,5,0,0},
                    {0,0,0,0},
                    {0,0,0,0}
                },
                new byte[,]{
                    {6,6,0,0},
                    {0,6,6,0},
                    {0,0,0,0},
                    {0,0,0,0}
                },
                new byte[,]{
                    {0,7,0,0},
                    {7,7,7,0},
                    {0,0,0,0},
                    {0,0,0,0}
                }
            };
            return form[(int)shapeType];
        }
        public void Draw(){
            for(int i=0;i<Shape.GetLength(0);i++){
                for(int j=0;j<Shape.GetLength(1);j++){
                    if(Shape[i,j]!=0)
                        Raylib.DrawRectangle(PosX+(j*BlockSize+j*BlockSpacing), PosY+(i*BlockSize+i*BlockSpacing), BlockSize, BlockSize, ColorScheme[Shape[i,j]]);
                }
            }
        }
        public void Draw(int posX, int posY){
            for(int i=0;i<Shape.GetLength(0);i++){
                for(int j=0;j<Shape.GetLength(1);j++){
                    if(Shape[i,j]!=0)
                        Raylib.DrawRectangle(posX+(j*BlockSize+j*BlockSpacing), posY+(i*BlockSize+i*BlockSpacing), BlockSize, BlockSize, ColorScheme[Shape[i,j]]);
                }
            }
        }
        public bool MoveDown(Grid grid){
            if(CanMove(grid, Direction.Bottom)){
                GridPosY += 1;
                PosY += BlockSize + BlockSpacing;
                return true;
            }else{
                Insert(grid);
                return false;
            }
        }
        public bool MoveLeft(Grid grid){
            if(CanMove(grid, Direction.Left)){
                GridPosX -= 1;
                PosX -= BlockSize + BlockSpacing;
                return true;
            }
            return false;
        }
        public bool MoveRight(Grid grid){
            if(CanMove(grid, Direction.Right)){
                GridPosX += 1;
                PosX += BlockSize + BlockSpacing;
                return true;
            }
            return false;
        }
        public void Insert(Grid grid){
            for(int i=0;i<Shape.GetLength(0);i++){
                for(int j=0;j<Shape.GetLength(1);j++){
                    if(Shape[i,j]==0){
                        continue;
                    }
                    int gridCoordX = GridPosX+j;
                    int gridCoordY = GridPosY+i;
                    grid.Contents[gridCoordY, gridCoordX] = Shape[i,j];
                }
            }
        }
        public bool CanMove(Grid grid, Direction direction){
            int dirX = 0;
            int dirY = 0;
            switch(direction){
                case Direction.Bottom:
                    dirY = 1;
                break;
                case Direction.Left:
                    dirX = -1;
                break;
                case Direction.Right:
                    dirX = 1;
                break;
                case Direction.Top:
                    dirY = -1;
                break;
            }
            foreach(int[] edge in GetEdgeCoordinates(direction)){
                if(edge == null){
                    continue;
                }
                if(edge[0]+GridPosY+dirY>=grid.Contents.GetLength(0) || edge[1]+GridPosX+dirX>=grid.Contents.GetLength(1)){
                    return false;
                }
                if(edge[0]+GridPosY+dirY<0 || edge[1]+GridPosX+dirX<0){
                    return false;
                }
                if(grid.Contents[edge[0]+GridPosY+dirY,edge[1]+GridPosX+dirX]!=0){
                    return false;
                }
            }
            return true;
        }
        public enum Direction{
            Bottom,
            Left,
            Right,
            Top

        }
        private int[][] GetEdgeCoordinates(Direction direction){
            int[][] edges = new int[4][];
            switch(direction){
                case Direction.Bottom:
                    for(int j=0;j<Shape.GetLength(1);j++){
                        for(int i=Shape.GetLength(0)-1;i>=0;i--){
                            if(Shape[i,j]!=0){
                                edges[j] = [i,j];
                                break;
                            }
                        }
                    }
                break;
                case Direction.Left:
                    for(int i=0;i<Shape.GetLength(0);i++){
                        for(int j=0;j<Shape.GetLength(1);j++){
                            if(Shape[i,j]!=0){
                                edges[i] = [i,j];
                                break;
                            }
                        }
                    }
                break;
                case Direction.Right:
                    for(int i=0;i<Shape.GetLength(0);i++){
                        for(int j=Shape.GetLength(1)-1;j>=0;j--){
                            if(Shape[i,j]!=0){
                                edges[i] = [i,j];
                                break;
                            }
                        }
                    }
                break;
                case Direction.Top:
                    for(int j=0;j<Shape.GetLength(1);j++){
                        for(int i=0;i<Shape.GetLength(0);i++){
                            if(Shape[i,j]!=0){
                                edges[j] = [i,j];
                                break;
                            }
                        }
                    }
                break;
            }
            return edges;
        }
        public bool CanPlace(byte[,] shape, Grid grid){
            int shapeWidth = shape.GetLength(1);
            int shapeHeight = shape.GetLength(0);
            int gridWidth = grid.Contents.GetLength(1);
            int gridHeight = grid.Contents.GetLength(0);
            for(int i=0;i<shapeHeight;i++){
                for(int j=0;j<shapeWidth;j++){
                    if(shape[i,j]==0)
                        continue;
                    if(i+GridPosY>=gridHeight || j+GridPosX>=gridWidth)
                        return false;
                    if(i+GridPosY<0 || j+GridPosX<0)
                        return false;
                    if(grid.Contents[i+GridPosY,j+GridPosX]!=0)
                        return false;
                }
            }
            return true;
        }
        public bool CanGenerate(Grid grid){
            int shapeWidth = Shape.GetLength(1);
            int shapeHeight = Shape.GetLength(0);
            int gridWidth = grid.Contents.GetLength(1);
            int gridHeight = grid.Contents.GetLength(0);
            for(int i=0;i<shapeHeight;i++){
                for(int j=0;j<shapeWidth;j++){
                    if(Shape[i,j]==0)
                        continue;
                    if(i>=gridHeight || j>=gridWidth)
                        return false;
                    if(grid.Contents[i,j]!=0)
                        return false;
                }
            }
            return true;
        }
    }
}