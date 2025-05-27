using SLAE.Utils;

namespace SLAE.Services {
    public class Matrix {
        public int Rows {get; init;}
        public int Columns {get; init;}
        public double[,] MatrixArray {get; private set;}

        public Matrix(int rows, int columns) {
            if (rows <= 0) throw new ArgumentOutOfRangeException(nameof(rows), StringUtils.MatrixErrorMessages["ArgumentOutOfRangeException_Rows"]);
            if (columns <= 0) throw new ArgumentOutOfRangeException(nameof(columns), StringUtils.MatrixErrorMessages["ArgumentOutOfRangeException_Columns"]);
            Rows = rows;
            Columns = columns;
            MatrixArray = new double[rows, columns];
        }

        public double this[int row, int column] {
            get {
                if (row < 0 || row >= Rows) throw new ArgumentException(StringUtils.MatrixErrorMessages["ArgumentException_Row"], nameof(row));
                if (column < 0 || column >= Columns) throw new ArgumentException(StringUtils.MatrixErrorMessages["ArgumentException_Column"], nameof(column));
                return MatrixArray[row, column];
            }
            set {
                if (row < 0 || row >= Rows) throw new ArgumentException(StringUtils.MatrixErrorMessages["ArgumentException_Row"], nameof(row));
                if (column < 0 || column >= Columns) throw new ArgumentException(StringUtils.MatrixErrorMessages["ArgumentException_Column"], nameof(column));
                MatrixArray[row, column] = value;
            }
        }

        public Matrix Clone() {
            Matrix copy = new Matrix(Rows, Columns);
            for (int i = 0; i < Rows; i++)
                for (int j = 0; j < Columns; j++)
                    copy[i, j] = MatrixArray[i, j];
            return copy;
        }

        public double SumAbsExcept(int row, int id) {
            if (row < 0 || row >= Rows) throw new IndexOutOfRangeException("Index is out of range!");
            double result = 0.0;
            for (int i = 0; i < Columns; i++) if (i!= id) result += Math.Abs(MatrixArray[row, i]);
            return result;
        }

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
                    hash = HashCode.Combine(hash, MatrixArray[i, j]);
                }
            }
            return hash;
        }

        public static Matrix operator +(Matrix matrix1, Matrix matrix2) {
            if (matrix1 is null) throw new ArgumentNullException(nameof(matrix1), StringUtils.MatrixErrorMessages["ArgumentNullException"]);
            if (matrix2 is null) throw new ArgumentNullException(nameof(matrix2), StringUtils.MatrixErrorMessages["ArgumentNullException"]);
            if (matrix1.Rows != matrix2.Rows || matrix1.Columns != matrix2.Columns) throw new InvalidOperationException(StringUtils.MatrixErrorMessages["InvalidOperationException_Add"]);
            Matrix result = new Matrix(matrix1.Rows, matrix1.Columns);
            for (int i = 0; i < matrix1.Rows; i++) {
                for (int j = 0; j < matrix1.Columns; j++) {
                    result[i, j] = matrix1[i, j] + matrix2[i, j];
                }
            }
            return result;
        }

        public static Matrix operator -(Matrix matrix1, Matrix matrix2) {
            if (matrix1 is null) throw new ArgumentNullException(nameof(matrix1), StringUtils.MatrixErrorMessages["ArgumentNullException"]);
            if (matrix2 is null) throw new ArgumentNullException(nameof(matrix2), StringUtils.MatrixErrorMessages["ArgumentNullException"]);
            if (matrix1.Rows != matrix2.Rows || matrix1.Columns != matrix2.Columns) throw new InvalidOperationException(StringUtils.MatrixErrorMessages["InvalidOperationException_Sub"]);
            Matrix result = new Matrix(matrix1.Rows, matrix1.Columns);
            for (int i = 0; i < matrix1.Rows; i++) {
                for (int j = 0; j < matrix1.Columns; j++) {
                    result[i, j] = matrix1[i, j] - matrix2[i, j];
                }
            }
            return result;
        }

        public static Matrix operator *(Matrix matrix1, Matrix matrix2) {
            if (matrix1 is null) throw new ArgumentNullException(nameof(matrix1), StringUtils.MatrixErrorMessages["ArgumentNullException"]);
            if (matrix2 is null) throw new ArgumentNullException(nameof(matrix2), StringUtils.MatrixErrorMessages["ArgumentNullException"]);
            if (matrix1.Columns != matrix2.Rows) throw new InvalidOperationException(StringUtils.MatrixErrorMessages["InvalidOperationException_Mult"]);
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

        public Matrix GetTransposed() {
            Matrix matrix = new Matrix(Columns, Rows);
            for (int i = 0; i < Columns; i++) {
                for (int j = 0; j < Rows; j++) {
                    matrix[i, j] = MatrixArray[j, i];
                }
            }
            return matrix;
        }

        public Matrix GetSubMatrix(int rowStart, int colStart, int numRows, int numCols) {
            if (rowStart < 0 || rowStart + numRows > Rows || colStart < 0 || colStart + numCols > Columns) {
                throw new ArgumentOutOfRangeException(StringUtils.MatrixErrorMessages["ArgumentOutOfRangeException"]);
            }

            Matrix result = new Matrix(numRows, numCols);
            for (int i = 0; i < numRows; i++) {
                for (int j = 0; j < numCols; j++) {
                    result[i, j] = this[rowStart + i, colStart + j];
                }
            }
            return result;
        }

        private Matrix GetMinorMatrix(int rowToRemove, int colToRemove) {
            Matrix result = new Matrix(Rows - 1, Columns - 1);
            int r = 0;
            for (int i = 0; i < Rows; i++) {
                if (i == rowToRemove) continue;
                int c = 0;
                for (int j = 0; j < Columns; j++) {
                    if (j == colToRemove) continue;
                    result[r, c] = this[i, j];
                    c++;
                }
                r++;
            }
            return result;
        }

        public double Determinant() {
            if (Rows != Columns)
                throw new InvalidOperationException(StringUtils.MatrixErrorMessages["InvalidOperationException"]);

            if (Rows == 1) return MatrixArray[0, 0];

            if (Rows == 2) return MatrixArray[0, 0] * MatrixArray[1, 1] - MatrixArray[0, 1] * MatrixArray[1, 0];

            double det = 0.0;
            for (int j = 0; j < Columns; j++) {
                Matrix minorMatrix = GetMinorMatrix(0, j);
                double cofactor = ((j % 2 == 0) ? 1 : -1) * MatrixArray[0, j] * minorMatrix.Determinant();
                det += cofactor;
            }
            return det;
        }

        public string ToString(int accuracy) {
            string result = "";
            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    result += StringUtils.CutDigits(MatrixArray[i, j], accuracy);
                    if (j != Columns - 1) result += " ";
                }
                if (i != Rows - 1) result += "\n";
            }
            return result;
        }
    }

    public class MatrixNullable {
        public int Rows { get; init; }
        public int Columns { get; init; }
        public double?[,] MatrixArray { get; private set; }

        public MatrixNullable(int rows, int columns) {
            if (rows <= 0) throw new ArgumentOutOfRangeException(nameof(rows), StringUtils.MatrixErrorMessages["ArgumentOutOfRangeException_Rows"]);
            if (columns <= 0) throw new ArgumentOutOfRangeException(nameof(columns), StringUtils.MatrixErrorMessages["ArgumentOutOfRangeException_Columns"]);
            Rows = rows;
            Columns = columns;
            MatrixArray = new double?[rows, columns];
        }

        public double? this[int row, int column] {
            get {
                if (row < 0 || row >= Rows) throw new ArgumentException(StringUtils.MatrixErrorMessages["ArgumentException_Row"], nameof(row));
                if (column < 0 || column >= Columns) throw new ArgumentException(StringUtils.MatrixErrorMessages["ArgumentException_Column"], nameof(column));
                return MatrixArray[row, column];
            }
            set {
                if (row < 0 || row >= Rows) throw new ArgumentException(StringUtils.MatrixErrorMessages["ArgumentException_Row"], nameof(row));
                if (column < 0 || column >= Columns) throw new ArgumentException(StringUtils.MatrixErrorMessages["ArgumentException_Column"], nameof(column));
                MatrixArray[row, column] = value;
            }
        }

        public (int Row, int Column)? FindFirstNullPosition() {
            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    if (MatrixArray[i, j] == null) return (i, j);
                }
            }
            return null;
        }

        public bool IsTopLeftSubmatrixNull(int? numRows, int? numCols) {
            if (numRows == null) numRows = Rows;
            if (numCols == null) numCols = Columns;
            if (numRows < 0 || numRows > Rows || numCols < 0 || numCols > Columns) {
                throw new ArgumentOutOfRangeException(StringUtils.MatrixErrorMessages["ArgumentOutOfRangeException"]);
            }
            for (int i = 0; i < numRows; i++) {
                for (int j = 0; j < numCols; j++) {
                    if (MatrixArray[i, j] != null) return false;
                }
            }
            return true;
        }

        public Matrix? ToMatrix() {
            Matrix result = new Matrix(Rows, Columns);
            for (int i = 0; i < Rows; i++) {
                for (int j = 0; j < Columns; j++) {
                    if (MatrixArray[i, j] == null) return null;
                    result[i, j] = MatrixArray[i, j].Value;
                }
            }
            return result;
        }
    }
}