using System.Diagnostics;
using SLAE.Utils;

namespace SLAE.Services {
    public class AlgorithmData {
        public Matrix result;
        public List<Matrix> IterationsList {get; private set;}
        public int IterationsQuantity {get; private set;}
        public int Comparisons {get; private set;}
        public Stopwatch Time {get; private set;}
        public int MaxIterations {get; private set;}
        
        public AlgorithmData(int resultSize, int maxIterationsInList = 50000) {
            result = new Matrix(resultSize, 1);
            IterationsList = new List<Matrix>();
            IterationsQuantity = 0;
            Comparisons = 0;
            Time = new Stopwatch();
            Time.Start();
            MaxIterations = maxIterationsInList;
        }

        public void IncrementComparisons() => Comparisons++;

        public void AddIteration(Matrix iteration) {
            if (IterationsQuantity < MaxIterations) IterationsList.Add(iteration);
            IterationsQuantity++;
        }

        public void StopTime() => Time.Stop();
    }

    public class SlaeIteratingSolver {
        private Matrix coefficientsMatrix;
        private Matrix constantsMatrix;

        public SlaeIteratingSolver(Matrix coefficients, Matrix constants) {
            if (coefficients.Rows != coefficients.Columns) throw new ArgumentException("The matrix must be square");
            coefficientsMatrix = coefficients;
            constantsMatrix = constants;
        }

        public bool JacobiAndGaussSeidelCondition() {
            for (int i = 0; i < coefficientsMatrix.Rows; i++) {
                if (MathUtils.AreDoublesEqual(coefficientsMatrix[i, i], 0.0)) return false;
                if (coefficientsMatrix.AbsSumInRow(i) > 2.0*Math.Abs(coefficientsMatrix[i, i])) return false;
            }
            return true;
        }

        private AlgorithmData GeneralJacobiAndGaussMethod(double epsilon, int maxIterationList, int maxIterationsMethod, bool isJacobi) {
            if (!JacobiAndGaussSeidelCondition()) throw new ArgumentException("It is impossiable to solve the matrix!");
            AlgorithmData data = new AlgorithmData(coefficientsMatrix.Rows, maxIterationList);
            for (int i = 0; i < data.result.Rows; i++) {
                data.IncrementComparisons();
                data.result[i, 0] = constantsMatrix[i, 0]/coefficientsMatrix[i, i];
            }
            data.IncrementComparisons();
            data.AddIteration(data.result.Clone().Transpose());

            int iteration = 0;
            double maxDelta;
            do {
                data.IncrementComparisons();
                maxDelta = 0.0;
                Matrix prevResult = data.result.Clone();
                for (int i = 0; i < data.result.Rows; i++) {
                    data.IncrementComparisons();
                    double sumRow = 0.0;
                    for (int j = 0; j < data.result.Rows; j++) {
                        data.IncrementComparisons();
                        if (i != j) {
                            if (isJacobi) sumRow += coefficientsMatrix[i, j]*prevResult[j, 0];
                            else sumRow += coefficientsMatrix[i, j]*data.result[j, 0];
                        }
                        data.IncrementComparisons();
                    }
                    data.IncrementComparisons();

                    data.result[i, 0] = (constantsMatrix[i, 0]-sumRow)/coefficientsMatrix[i,i];
                    double delta = Math.Abs(data.result[i, 0]-prevResult[i, 0]);
                    if (delta > maxDelta) maxDelta = delta;
                }
                data.IncrementComparisons();

                data.AddIteration(data.result.Clone().Transpose());
            } while (maxDelta >= epsilon && ++iteration <= maxIterationsMethod);
            data.IncrementComparisons();

            data.StopTime();
            return data;
        }

        public AlgorithmData JacobiIterationMethod(double epsilon, int maxIterationList = 50000, int maxIterationsMethod = 1000000) {
            return GeneralJacobiAndGaussMethod(epsilon, maxIterationList, maxIterationsMethod, true);
        }

        public AlgorithmData GaussSeidelMethod(double epsilon, int maxIterationList = 50000, int maxIterationsMethod = 1000000) {
            return GeneralJacobiAndGaussMethod(epsilon, maxIterationList, maxIterationsMethod, false);
        }

        public AlgorithmData SteepestDescentMethod(double epsilon, int maxIterationList = 50000, int maxIterationsMethod = 1000000) {
            AlgorithmData data = new AlgorithmData(coefficientsMatrix.Rows, maxIterationList);
            
            data.StopTime();
            return data;
        }
    }
}