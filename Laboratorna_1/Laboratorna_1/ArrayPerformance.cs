using System;

namespace LabArraysTiming
{
    public static class ArrayPerformance
    {
        public static int Measure1D(Paper[] a)
        {
            int start = Environment.TickCount;
            for (int i = 0; i < a.Length; i++)
                a[i].Title = a[i].Title + "!";
            return Environment.TickCount - start;
        }

        public static int MeasureRect2D(Paper[,] a, int nRows, int nCols)
        {
            int start = Environment.TickCount;
            for (int r = 0; r < nRows; r++)
                for (int c = 0; c < nCols; c++)
                    a[r, c].Title = a[r, c].Title + "!";
            return Environment.TickCount - start;
        }

        public static int MeasureJaggedEqual(Paper[][] a, int nRows, int nCols)
        {
            int start = Environment.TickCount;
            for (int r = 0; r < nRows; r++)
                for (int c = 0; c < nCols; c++)
                    a[r][c].Title = a[r][c].Title + "!";
            return Environment.TickCount - start;
        }

        public static int MeasureDynamicJaggedArray(Paper[][] a)
        {
            int start = Environment.TickCount;
            for (int r = 0; r < a.Length; r++)
                for (int c = 0; c < a[r].Length; c++)
                    a[r][c].Title = a[r][c].Title + "!";
            return Environment.TickCount - start;
        }
    }
}