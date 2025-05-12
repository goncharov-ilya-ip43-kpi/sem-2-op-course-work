namespace SLAE.Utils {
    public class MathUtils {
        public static bool AreDoublesEqual(double a, double b, double epsilon = 1e-10) => Math.Abs(a - b) < epsilon;
        public static double TruncateDecimal(double value, int digits) {
            if (digits > 15 || digits < 0) throw new ArgumentOutOfRangeException("Digits number can be only int in range from 0 to 15");            
            double factor = Math.Pow(10, digits);
            return Math.Truncate(value * factor) / factor;
        }
    }
}