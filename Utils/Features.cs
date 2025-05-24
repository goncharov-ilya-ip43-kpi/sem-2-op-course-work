using SLAE.Services;

namespace SLAE.Utils {
    public static class MathUtils {
        public static bool AreDoublesEqual(double a, double b, double epsilon = 1e-15) => Math.Abs((double)(a - b)) < epsilon;
    }

    public static class StringUtils {
        public static readonly Dictionary<string, string> MatrixErrorMessages = new Dictionary<string, string> {
            {"ArgumentNullException", "Matrix can not has type null"},
            {"ArgumentOutOfRangeException", "Rows and cols should be in its range"},
            {"ArgumentOutOfRangeException_Rows", "Rows cannot be negative or be 0"},
            {"ArgumentOutOfRangeException_Columns", "Columns cannot be negative or be 0"},
            {"ArgumentException_Row", "Row must be in range of its matrix"},
            {"ArgumentException_Column", "Column must be in range of its matrix"},
            {"InvalidOperationException_Add_Sub", "Rows of both matrix and collumns of both matrix must be equal"},
            {"InvalidOperationException_Mult", "Collumns of first matrix should be equal to rows of secound matrix"},
            {"InvalidOperationException", "Matrix must be square to compute determinant"},
        };

        public static readonly Dictionary<string, SolveMethods> MethodNameToEnumMap = new Dictionary<string, SolveMethods> {
            {"Jacobi", SolveMethods.JacobiMethod},
            {"Gauss–Seidel", SolveMethods.GaussSeidelMethod},
            {"Steepest descent", SolveMethods.SteepestDescentMethod},
        };

        public static string? GetMethodNameByValue(SolveMethods value) {
            foreach (var pair in MethodNameToEnumMap) {
                if (pair.Value == value) return pair.Key;
            }
            return null;
        }

        public static string ToSubscript(int number) {
            string normal = number.ToString();
            string result = "";
            foreach (char c in normal) {
                result += c switch {
                    '0' => '₀',
                    '1' => '₁',
                    '2' => '₂',
                    '3' => '₃',
                    '4' => '₄',
                    '5' => '₅',
                    '6' => '₆',
                    '7' => '₇',
                    '8' => '₈',
                    '9' => '₉',
                    _ => c
                };
            }
            return result;
        }

        public static string CutDigits(double value, int accuracy) {
            double truncated = Math.Truncate(value * Math.Pow(10, accuracy)) / Math.Pow(10, accuracy);
            return truncated.ToString($"G{accuracy}");
        }
    }

    public static class CharUtils {
        public static bool Contains(char ch, char[] chars) {
            foreach (char c in chars)
                if (c == ch) return true;
            return false;
        }
    }
}