using SLAE.Services;
using SLAE.Utils;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;

namespace SLAE.Forms {
    public partial class SolutionForm : Form {
        private SlaeIteratingSolver _slaeModel;
        private SlaeData.InputData _input;
        private SlaeData.OutputData _output;

        public SolutionForm(SlaeData.InputData data) {
            InitializeComponent();

            _slaeModel = new SlaeIteratingSolver(data);
            _input = data;
            _output = _slaeModel.Data.Output;
        }

        private void SolutionForm_Load(object sender, EventArgs e) {
            void ThrowError(string text) {
                DialogResult result = MessageBox.Show(
                    text,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }

            bool Validate() {
                string jacobiAndGaussSeidelErrorMessage = "Jacobi and Gauss–Seidel convergence condition is not satisfied: diagonal dominance matrix is required";
                bool validated = true;
                switch (_input.Method) {
                    case SolveMethods.JacobiMethod:
                        if (!_slaeModel.JacobiAndGaussSeidelCondition()) {
                            ThrowError(jacobiAndGaussSeidelErrorMessage);
                            validated = false;
                        }
                        break;
                    case SolveMethods.GaussSeidelMethod:
                        if (!_slaeModel.JacobiAndGaussSeidelCondition()) {
                            ThrowError(jacobiAndGaussSeidelErrorMessage);
                            validated = false;
                        }
                        break;
                    case SolveMethods.SteepestDescentMethod:
                        if (!_slaeModel.SteepestDescentCondition()) {
                            ThrowError("Steepest Descent Method requires a symmetric and positive definite matrix");
                            validated = false;
                        }
                        break;
                    default:
                        ThrowError("Unknown method");
                        validated = false;
                        break;
                }
                return validated;
            }

            void SetLabels() {
                labelMethodNameValue.Text = StringUtils.GetMethodNameByValue(_input.Method) ?? "None";
                labelAccuracyValue.Text = _input.Accuracy.ToString();
                labelMaxIterRemValue.Text = _input.MaxIterRem.ToString();
                labelMaxIterMethValue.Text = _input.MaxIterMeth.ToString();
                labelTimeValue.Text = _output.Time.TotalMilliseconds.ToString("G15") + " ms";
                labelIterValue.Text = _output.Iterations.ToString();
                labelCompValue.Text = _output.Comparisons.ToString();
            }

            void SetDataGridViewSystem() {
                for (int i = 0; i < _input.Size; i++) {
                    dataGridViewSystem.Columns.Add($"colX{i + 1}", $"X{StringUtils.ToSubscript(i + 1)}");
                    dataGridViewSystem.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                }
                dataGridViewSystem.Columns.Add("colB", "B");
                dataGridViewSystem.Columns[_input.Size].SortMode = DataGridViewColumnSortMode.NotSortable;

                for (int i = 0; i < _input.Size; i++) {
                    dataGridViewSystem.Rows.Add();
                    dataGridViewSystem.Rows[i].HeaderCell.Value = (i + 1).ToString();

                    for (int j = 0; j < _input.Size; j++) dataGridViewSystem.Rows[i].Cells[j].Value = _input.Coefs[i, j];
                    dataGridViewSystem.Rows[i].Cells[_input.Size].Value = _input.Consts[i, 0];
                }
            }

            void SetDataGridViewSolving() {
                dataGridViewSolving.Columns.Add("colValue", "Value");
                dataGridViewSolving.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
                for (int i = 0; i < _input.Size; i++) {
                    dataGridViewSolving.Rows.Add();
                    dataGridViewSolving.Rows[i].HeaderCell.Value = $"X{StringUtils.ToSubscript(i + 1)}";                    
                    dataGridViewSolving.Rows[i].Cells[0].Value = StringUtils.CutDigits(_output.Roots[i, 0], _input.Accuracy);
                }
            }

            void SetDataGridViewIter() {
                int iterListSize = _output.IterationsList.Count;
                if (iterListSize > 0) {
                    dataGridViewIter.Columns.Add("colValue", "Value");
                    dataGridViewIter.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;
                    for (int i = 0; i < _input.Size; i++) {
                        dataGridViewIter.Rows.Add();
                        dataGridViewIter.Rows[i].HeaderCell.Value = $"X{StringUtils.ToSubscript(i + 1)}";
                    }

                    numericUpDownIterNumberValue.Maximum = iterListSize;
                    ChangeNumericUpDownIterNumberValue((int)numericUpDownIterNumberValue.Value);

                    string tipMessage = $"Range is in 1 - {iterListSize}";
                    if (iterListSize == 1) tipMessage = $"There is only one iteration that was remembered";
                    toolTipIterNumberRange.SetToolTip(numericUpDownIterNumberValue, tipMessage);
                }
                else {
                    toolTipIterNumberRange.SetToolTip(numericUpDownIterNumberValue, "Zero iterations was remembered");
                    numericUpDownIterNumberValue.Enabled = false;
                }
            }

            void DrawSchedule() {
                double a1 = _input.Coefs[0, 0];
                double b1 = _input.Coefs[0, 1];
                double c1 = _input.Consts[0, 0];
                double a2 = _input.Coefs[1, 0];
                double b2 = _input.Coefs[1, 1];
                double c2 = _input.Consts[1, 0];
                double cbDivision1 = c1 / b1;
                double cbDivision2 = c2 / b2;

                double? FunctionEq1(double x) {
                    return !MathUtils.AreDoublesEqual(a1, 0.0) ? (c1 - (b1 * x)) / a1 : null;
                }

                double? FunctionEq2(double x) {
                    return !MathUtils.AreDoublesEqual(a2, 0.0) ? (c2 - (b2 * x)) / a2 : null;
                }

                if (_input.Size == 2) {
                    var plotModel = new PlotModel { Title = "Schedule" };
                    double x2 = _output.Roots[1, 0];
                    double minRange = x2 - 500;
                    double maxRange = x2 + 500;
                    double step = 0.1;

                    plotModel.Axes.Add(new LinearAxis {
                        Position = AxisPosition.Bottom,
                        Title = "X",
                        Minimum = minRange,
                        Maximum = maxRange,
                        AxislineStyle = LineStyle.Solid,
                        AxislineColor = OxyColors.Black
                    });

                    plotModel.Axes.Add(new LinearAxis {
                        Position = AxisPosition.Left,
                        Title = "Y",
                        Minimum = minRange,
                        Maximum = maxRange,
                        AxislineStyle = LineStyle.Solid,
                        AxislineColor = OxyColors.Black
                    });

                    var line1 = new LineSeries { Color = OxyColors.Blue, Title = "Eq. #1" };
                    var line2 = new LineSeries { Color = OxyColors.Red, Title = "Eq. #2" };

                    double x = minRange;
                    do {
                        double? y1 = FunctionEq1(x);
                        double? y2 = FunctionEq2(x);

                        if (y1 == null && y2 != null) {
                            line1.Points.Add(new DataPoint(cbDivision1, (double) y2));
                            line2.Points.Add(new DataPoint(x, (double) y2));
                        } else if (y1 != null && y2 == null) {
                            line1.Points.Add(new DataPoint(x, (double) y1));
                            line2.Points.Add(new DataPoint(cbDivision2, (double) y1));
                        } else if (y1 != null && y2 != null) {
                            line1.Points.Add(new DataPoint(x, (double) y1));
                            line2.Points.Add(new DataPoint(x, (double) y2));
                        }
                        x += step;
                    } while (x <= maxRange);

                    plotModel.Series.Add(line1);
                    plotModel.Series.Add(line2);

                    plotViewSchedule.Model = plotModel;
                    plotViewSchedule.Visible = true;
                    AutoScroll = true;

                    plotViewSchedule.MouseWheel += (s, e) => {
                        if (e is HandledMouseEventArgs he)
                            he.Handled = true;
                    };
                }
            }

            if (Validate()) {
                try {
                    _slaeModel.Solve();
                } catch (DivideByZeroException) {
                    ThrowError("Division by zero error! Chose lower accuracy to fix that");
                    Close();
                }
                SetDataGridViewSystem();
                SetDataGridViewSolving();
                SetDataGridViewIter();
                SetLabels();
                DrawSchedule();
            }
            else {
                Close();
            }
        }

        private void ChangeNumericUpDownIterNumberValue(int value) {
            dataGridViewIter.Columns[0].HeaderText = $"Value (iteration {value})";
            if (value >= 1 && value <= _output.IterationsList.Count) {
                for (int i = 0; i < _input.Size; i++) {
                    dataGridViewIter.Rows[i].Cells[0].Value = StringUtils.CutDigits(_output.IterationsList[value - 1][i, 0], _input.Accuracy);
                }
            }
        }

        private void numericUpDownIterNumberValue_ValueChanged(object sender, EventArgs e) {
            ChangeNumericUpDownIterNumberValue((int)((NumericUpDown)sender).Value);
        }

        private void buttonFileSaving_Click(object sender, EventArgs e) {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            saveFileDialog.Title = "Save file";
            if (saveFileDialog.ShowDialog() == DialogResult.OK) {
                string filePath = saveFileDialog.FileName;
                FileService file = new FileService(_slaeModel.Data);
                file.Save(filePath);
            }
        }
    }
}