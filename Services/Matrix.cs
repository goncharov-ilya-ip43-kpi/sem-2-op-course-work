using SLAE.Utils;

namespace SLAE.Services {
    public class Matrix {
        private static readonly Dictionary<string, string> messErrors = new Dictionary<string, string> {
            {"ArgumentNullException", "Matrix can not has type null"},
            {"ArgumentOutOfRangeException_Rows", "Rows cannot be negative or be 0"},
            {"ArgumentOutOfRangeException_Columns", "Columns cannot be negative or be 0"},
            {"ArgumentException_Row", "Row must be in range of its matrix"},
            {"ArgumentException_Column", "Column must be in range of its matrix"},
            {"InvalidOperationException_Add_Sub", "Rows of both matrix and collumns of both matrix must be equal"},
            {"InvalidOperationException_Mult", "Collumns of first matrix should be equal to rows of secound matrix"},
        };

        public int Rows {get; init;}
        public int Columns {get; init;}
        public double[,] Array {get; private set;}

        public Matrix(int rows, int columns) {
            if (rows <= 0) throw new ArgumentOutOfRangeException(nameof(rows), messErrors["ArgumentOutOfRangeException_Rows"]);
            if (columns <= 0) throw new ArgumentOutOfRangeException(nameof(columns), messErrors["ArgumentOutOfRangeException_Columns"]);
            Rows = rows;
            Columns = columns;
            Array = new double[rows, columns];
        }

        public Matrix(double[,] array) {
            if (array is null) throw new ArgumentNullException(nameof(array), messErrors["ArgumentNullException"]);
            Rows = array.GetLength(0);
            Columns = array.GetLength(1);
            Array = array;
        }

        public double this[int row, int column] {
            get {
                if (row < 0 || row >= Rows) throw new ArgumentException(messErrors["ArgumentException_Row"], nameof(row));
                if (column < 0 || column >= Columns) throw new ArgumentException(messErrors["ArgumentException_Column"], nameof(row));
                return Array[row, column];
            }
            set {
                if (row < 0 || row >= Rows) throw new ArgumentException(messErrors["ArgumentException_Row"], nameof(row));
                if (column < 0 || column >= Columns) throw new ArgumentException(messErrors["ArgumentException_Column"], nameof(row));
                Array[row, column] = value;
            }
        }

        public Matrix Clone() => new Matrix(Array);
        public static bool operator ==(Matrix left, Matrix right) {
            if (left is null || right is null) return false;
            return left.Equals(right);
        }

        public static bool operator !=(Matrix left, Matrix right) => !(left == right);

        public override bool Equals(object? obj) {
            if (obj is not Matrix matrix) return false;
            if (Rows != matrix.Rows || Columns != matrix.Columns) return false;
            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    if (!MathUtils.AreDoublesEqual(this[i, j], matrix[i, j])) return false;
                }
            }
            return true;
        }

        public override int GetHashCode() {
            int hash = HashCode.Combine(Rows, Columns);
            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    hash = HashCode.Combine(hash, Array[i, j]);
                }
            }
            return hash;
        }

        public double AbsSumInRow(int row) {
            if (row >= Rows || Rows < 0) throw new IndexOutOfRangeException("Index is out of range!");
            double result = 0.0;
            for (int j = 0; j < Columns; j++) result += Math.Abs(Array[row, j]);
            return result;
        }

        public static Matrix operator +(Matrix matrix1, Matrix matrix2) {
            if (matrix1 is null) throw new ArgumentNullException(nameof(matrix1), messErrors["ArgumentNullException"]);
            if (matrix2 is null) throw new ArgumentNullException(nameof(matrix2), messErrors["ArgumentNullException"]);
            if (matrix1.Rows != matrix2.Rows || matrix1.Columns != matrix2.Columns) throw new InvalidOperationException(messErrors["InvalidOperationException_Add"]);
            Matrix result = new Matrix(matrix1.Rows, matrix1.Columns);
            for (int i = 0; i < matrix1.Rows; i++) {
                for (int j = 0; j < matrix1.Columns; j++) {
                    result[i, j] = matrix1[i, j] + matrix2[i, j];
                }
            }
            return result;
        }

        public static Matrix operator -(Matrix matrix1, Matrix matrix2) {
            if (matrix1 is null) throw new ArgumentNullException(nameof(matrix1), messErrors["ArgumentNullException"]);
            if (matrix2 is null) throw new ArgumentNullException(nameof(matrix2), messErrors["ArgumentNullException"]);
            if (matrix1.Rows != matrix2.Rows || matrix1.Columns != matrix2.Columns) throw new InvalidOperationException(messErrors["InvalidOperationException_Sub"]);
            Matrix result = new Matrix(matrix1.Rows, matrix1.Columns);
            for (int i = 0; i < matrix1.Rows; i++) {
                for (int j = 0; j < matrix1.Columns; j++) {
                    result[i, j] = matrix1[i, j] - matrix2[i, j];
                }
            }
            return result;
        }

        public static Matrix operator *(Matrix matrix1, Matrix matrix2) {
            if (matrix1 is null) throw new ArgumentNullException(nameof(matrix1), messErrors["ArgumentNullException"]);
            if (matrix2 is null) throw new ArgumentNullException(nameof(matrix2), messErrors["ArgumentNullException"]);
            if (matrix1.Columns != matrix2.Rows) throw new InvalidOperationException(messErrors["InvalidOperationException_Mult"]);
            Matrix result = new Matrix(matrix1.Rows, matrix2.Columns);
            for (int i = 0; i < result.Rows; i++) {
                for (int j = 0; j < result.Columns; j++) {
                    double temp = 0;
                    for (int k = 0; k < matrix1.Columns; k++) {
                        temp += matrix1[i, k] * matrix2[k, j];
                    }
                    result[i, j] = temp;
                }
            }
            return result;
        }

        public Matrix Transpose() {
            Matrix matrix = new Matrix(Columns, Rows);
            for (int i = 0; i < Columns; i++) {
                for (int j = 0; j < Rows; j++) {
                    matrix[i, j] = Array[j, i];
                }
            }
            return matrix;
        }

        public override string ToString() {
            string result = "";
            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    result += Array[i, j];
                    if (j != Columns - 1) result += " ";
                }
                if (i != Rows - 1) result += "\n";
            }
            return result;
        }
    }
}