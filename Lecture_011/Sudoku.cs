namespace Lecture_011;

public class Sudoku
{
    private int [,] _matrix;

    public int this[int row, int col]
    {
        get 
        {
            if (row < 0 || row > _matrix.GetLength(0) - 1)
                return -1;
            
            if (col < 0 || col > _matrix.GetLength(1) - 1)
                return -1;

            return _matrix[row, col];
        }
        set 
        {
            if (value < 1 || value > _matrix.GetLength(0))
                return;

            _matrix[row, col] = value;
        }
    }

    public Sudoku(int[,] matrix)
    {
        _matrix = matrix;
    }
}
