namespace SLAE.Services {
    public static class FunctionPlotService {
        public static List<PointF> GetFunctionPoints(Func<double, double> func, double xStart, double xEnd, double step) {
            var points = new List<PointF>();
            for (double x = xStart; x <= xEnd; x += step) {
                float y = (float)func(x);
                points.Add(new PointF((float)x, y));
            }
            return points;
        }
    }
}