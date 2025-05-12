namespace SLAE.Utils {
    public class MathUtils {
        public static bool AreDoublesEqual(double a, double b, double epsilon = 1e-10) {
            return Math.Abs(a - b) < epsilon;
        }
    }
}