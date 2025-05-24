using System.Diagnostics;
using System.Globalization;
using SLAE.Utils;

namespace SLAE.Services {
    public enum SolveMethods {
        JacobiMethod,
        GaussSeidelMethod,
        SteepestDescentMethod
    }

    public struct SlaeData {
        public readonly struct InputData {
            public SolveMethods Method { get; init; }
            public int Size { get; init; }
            public Matrix Coefs { get; init; }
            public Matrix Consts { get; init; }
            public int Accuracy { get; init; }
            public double Epsilon { get; init; }
            public int MaxIterMeth { get; init; }
            public int MaxIterRem { get; init; }
            public InputData(SolveMethods method, Matrix coefs, Matrix consts, int accuracy, int maxIterMeth, int maxIterRem) {
                double CountEpsilon(int accuracy) {
                    string result = "0." + new string('0', accuracy - 1) + "1";
                    return double.Parse(result, CultureInfo.InvariantCulture);
                }
                Method = method;
                Size = coefs.Rows;
                Coefs = coefs;
                Consts = consts;
                Accuracy = accuracy;
                MaxIterMeth = maxIterMeth;
                MaxIterRem = maxIterRem;
                Epsilon = CountEpsilon(accuracy);
            }
        }

        public class OutputData {
            public Matrix Roots;
            public int Comparisons { get; private set; }
            public int Iterations { get; private set; }
            public List<Matrix> IterationsList { get; private set; }
            private Stopwatch _time;
            public TimeSpan Time { get { return _time.Elapsed; } }

            public OutputData(int size) {
                Roots = new Matrix(size, 1);
                IterationsList = new List<Matrix>();
                Iterations = 0;
                Comparisons = 0;
                _time = new Stopwatch();
            }
            
            public void IncrementComparisons() => Comparisons++;
            public void StartTime() => _time.Start();
            public void StopTime() => _time.Stop();
            public void IncrementIterations(int maxIterRem) {
                if (Iterations < maxIterRem) IterationsList.Add(Roots.Clone());
                Iterations++;
            }
            public void Reset() {
                Roots = new Matrix(Roots.Rows, 1);
                IterationsList = new List<Matrix>();
                Iterations = 0;
                Comparisons = 0;
                _time = new Stopwatch();
            }
        }

        public InputData Input { get; }
        public OutputData Output { get; private set; }

        public SlaeData(InputData inputData) {
            Input = inputData;
            Output = new OutputData(Input.Size);
        }

        public void IncrementIterations() => Output.IncrementIterations(Input.MaxIterRem);
    }

    public class SlaeIteratingSolver {
        private SlaeData _data;
        private SlaeData.InputData _input;
        private SlaeData.OutputData _output;

        public SlaeData Data { get { return _data; } }

        public SlaeIteratingSolver(SlaeData.InputData inputData) {
            _data = new SlaeData(inputData);
            _input = inputData;
            _output = _data.Output;
        }

        public bool JacobiAndGaussSeidelCondition() {
            for (int i = 0; i < _input.Size; i++) {
                if (_input.Coefs.SumAbsExcept(i, i) >= Math.Abs(_input.Coefs[i, i])) return false;
            }
            return true;
        }

        public bool SteepestDescentCondition() {
            if (_input.Coefs != _input.Coefs.GetTransposed()) return false;
            for (int i = 1; i <= _input.Size; i++) {
                Matrix subMatrix = _input.Coefs.GetSubMatrix(0, 0, i, i);
                double det = subMatrix.Determinant();
                if (det <= 0) return false;
            }
            return true;
        }

        public void Solve() {
            switch (_input.Method) {
                case SolveMethods.JacobiMethod:
                    _output.Reset();
                    GeneralJacobiAndGaussMethod(true);
                    break;
                case SolveMethods.GaussSeidelMethod:
                    _output.Reset();
                    GeneralJacobiAndGaussMethod(false);
                    break;
                case SolveMethods.SteepestDescentMethod:
                    _output.Reset();
                    SteepestDescentMethod();
                    break;
                default:
                    throw new NotSupportedException("Unknown method");
            }
        }

        private void GeneralJacobiAndGaussMethod(bool isJacobi) {
            if (!JacobiAndGaussSeidelCondition()) throw new ArgumentException("Matrix cannot be solved: diagonal dominance condition is not met");
            
            _output.StartTime();
            for (int i = 0; i < _input.Size; i++) {
                _output.IncrementComparisons();
                _output.Roots[i, 0] = _input.Consts[i, 0]/_input.Coefs[i, i];
            }

            _output.IncrementComparisons();
            _data.IncrementIterations();

            int iteration = 0;
            double maxDelta;
            do {
                _output.IncrementComparisons();
                maxDelta = 0.0;
                Matrix prevX = _output.Roots.Clone();
                for (int i = 0; i < _input.Size; i++) {
                    _output.IncrementComparisons();
                    double sumRow = 0.0;
                    for (int j = 0; j < _input.Size; j++) {
                        _output.IncrementComparisons();
                        if (i != j) {
                            if (isJacobi) sumRow += _input.Coefs[i, j]*prevX[j, 0];
                            else sumRow += _input.Coefs[i, j]*_output.Roots[j, 0];
                        }
                        _output.IncrementComparisons();
                    }

                    _output.IncrementComparisons();
                    _output.Roots[i, 0] = (_input.Consts[i, 0]-sumRow)/_input.Coefs[i,i];
                    double delta = Math.Abs(_output.Roots[i, 0]-prevX[i, 0]);
                    if (delta > maxDelta) maxDelta = delta;
                }

                _output.IncrementComparisons();
                _data.IncrementIterations();
            } while (maxDelta >= _input.Epsilon && ++iteration <= _input.MaxIterMeth);

            _output.IncrementComparisons();
            _output.StopTime();
        }

        private void SteepestDescentMethod() {
            if (!SteepestDescentCondition()) throw new ArgumentException("Matrix cannot be solved: it should be symmetric and positive definite");
            _output.StartTime();

            Matrix r = _input.Consts - _input.Coefs * _output.Roots;
            int iteration = 0;
            double maxDelta;
            do {
                _output.IncrementComparisons();
                Matrix Ar = _input.Coefs * r;
                double alphaNumerator = (r.GetTransposed() * r)[0, 0];
                double alphaDenominator = (r.GetTransposed() * Ar)[0, 0];
                if (MathUtils.AreDoublesEqual(alphaDenominator, 0)) {
                    _output.StopTime();
                    throw new DivideByZeroException("Division by zero while computing alpha.");
                }

                double alpha = alphaNumerator / alphaDenominator;
                Matrix prevX = _output.Roots.Clone();
                maxDelta = 0.0;
                for (int i = 0; i < _input.Size; i++) {
                    _output.IncrementComparisons();
                    _output.Roots[i, 0] = _output.Roots[i, 0] + alpha * r[i, 0];
                    double delta = Math.Abs(_output.Roots[i, 0] - prevX[i, 0]);
                    if (delta > maxDelta) maxDelta = delta;
                }

                _output.IncrementComparisons();
                _data.IncrementIterations();
                r = _input.Consts - _input.Coefs * _output.Roots;
            } while (maxDelta >= _input.Epsilon && ++iteration <= _input.MaxIterMeth);

            _output.IncrementComparisons();
            _output.StopTime();
        }
    }
}