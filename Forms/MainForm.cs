using SLAE.Services;
using SLAE.Utils;
using System.Globalization;

namespace SLAE.Forms {
    public struct NullableMatrixes {
        public int Size { get; }
        public MatrixNullable Coefs;
        public MatrixNullable Consts;

        public NullableMatrixes(int size) {
            Size = size;
            Coefs = new MatrixNullable(size, size);
            Consts = new MatrixNullable(size, 1);
        }
    }

    public partial class MainForm : Form {
        private NullableMatrixes slaeNullableMatrixes;

        public MainForm() => InitializeComponent();

        private void MainForm_Load(object sender, EventArgs e) {
            int startedSize = 2;
            CreateTable(startedSize);
            slaeNullableMatrixes = new NullableMatrixes(startedSize);
            foreach (string key in StringUtils.MethodNameToEnumMap.Keys) {
                comboBoxMethod.Items.Add(key);
            }

            comboBoxMethod.SelectedIndex = 0;
        }

        private void CreateTable(int size) {
            dataGridViewEqns.Rows.Clear();
            dataGridViewEqns.Columns.Clear();
            for (int i = 0; i < size; i++) {
                dataGridViewEqns.Columns.Add($"colX{i + 1}", $"X{StringUtils.ToSubscript(i + 1)}");
                dataGridViewEqns.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }

            dataGridViewEqns.Columns.Add("colB", "B");
            dataGridViewEqns.Columns[size].SortMode = DataGridViewColumnSortMode.NotSortable;

            for (int i = 0; i < size; i++) {
                dataGridViewEqns.Rows.Add();
                dataGridViewEqns.Rows[i].HeaderCell.Value = (i + 1).ToString();
            }
        }

        private void dataGridViewEqns_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e) {
            void Tb_KeyPress(object? sender, KeyPressEventArgs e) {
                char[] valid = { ',', '.', '-' };
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && !CharUtils.Contains(e.KeyChar, valid))
                    e.Handled = true;
            }
            if (e.Control is TextBox tb) {
                tb.KeyPress -= Tb_KeyPress;
                tb.KeyPress += Tb_KeyPress;
            }
        }

        private void dataGridViewEqns_CellValidating(object sender, DataGridViewCellValidatingEventArgs e) {
            const double MINVALUE = 1e-15;
            const double MAXVALUE = 9999999;
            
            string? cellValue = e.FormattedValue?.ToString();
            if ( cellValue == null) {
                SetError("Cell value is null!");
                return;
            }

            var culture = CultureInfo.CurrentCulture;
            var normalized = cellValue.Replace(',', culture.NumberFormat.NumberDecimalSeparator[0]).Replace('.', culture.NumberFormat.NumberDecimalSeparator[0]); 
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.CurrentCulture, out double value) && cellValue != "") {
                SetError("The program supports only real numbers!");
                return;
            }
            if (cellValue.Contains('e') || cellValue.Contains('E')) {
                SetError("The program does not support entering scientific notation!");
                return;
            }

            var parts = normalized.Split(culture.NumberFormat.NumberDecimalSeparator);
            if (parts.Length == 2 && parts[1].Length > 15) {
                SetError("There can be up to 15 digits after the decimal point!");
                return;
            }
            if ((Math.Abs(value) < MINVALUE || Math.Abs(value) > MAXVALUE) && value != 0) {
                SetError($"Allowed: 0 or {MINVALUE} < |number| < {MAXVALUE}");
                return;
            }

            dataGridViewEqns.Rows[e.RowIndex].ErrorText = "";
            if (slaeNullableMatrixes.Size != e.ColumnIndex)
                slaeNullableMatrixes.Coefs[e.RowIndex, e.ColumnIndex] = cellValue != "" ? value : null;
            else
                slaeNullableMatrixes.Consts[e.RowIndex, 0] = cellValue != "" ? value : null;

            void SetError(string message) {
                dataGridViewEqns.Rows[e.RowIndex].ErrorText = message;
                e.Cancel = true;
            }
        }

        private void buttonOk_Click(object sender, EventArgs e) {
            if (!slaeNullableMatrixes.Coefs.IsTopLeftSubmatrixNull(null, null) || !slaeNullableMatrixes.Consts.IsTopLeftSubmatrixNull(null, null)) {
                DialogResult result1 = MessageBox.Show(
                    "Cells are not empty. Are you sure you want to create a new table?",
                    "Warning",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );
                if (result1 == DialogResult.Yes) {
                    int min = (int)numericUpDownSize.Value < slaeNullableMatrixes.Size ? (int)numericUpDownSize.Value : slaeNullableMatrixes.Size;
                    DialogResult result2 = DialogResult.No;
                    if (!slaeNullableMatrixes.Coefs.IsTopLeftSubmatrixNull(min, min) || !slaeNullableMatrixes.Consts.IsTopLeftSubmatrixNull(min, null)) {
                        result2 = MessageBox.Show(
                            "There are filled cells in the new size range. Would you like to transfer values?",
                            "Warning",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning
                        );
                    }

                    NullableMatrixes tempNullMatrixes = new NullableMatrixes((int)numericUpDownSize.Value);
                    CreateTable((int)numericUpDownSize.Value);
                    if (result2 == DialogResult.Yes) {
                        for (int i = 0; i < min; i++) {
                            for (int j = 0; j < min; j++) {
                                dataGridViewEqns.Rows[i].Cells[j].Value = slaeNullableMatrixes.Coefs[i, j].ToString() ?? "";
                                tempNullMatrixes.Coefs[i, j] = slaeNullableMatrixes.Coefs[i, j];
                            }
                            dataGridViewEqns.Rows[i].Cells[(int)numericUpDownSize.Value].Value = slaeNullableMatrixes.Consts[i, 0].ToString() ?? "";
                            tempNullMatrixes.Consts[i, 0] = slaeNullableMatrixes.Consts[i, 0];
                        }
                    }
                    slaeNullableMatrixes = tempNullMatrixes;
                }
            } else {
                slaeNullableMatrixes = new NullableMatrixes((int)numericUpDownSize.Value);
                CreateTable((int)numericUpDownSize.Value);
            }
        }

        private void buttonCalc_Click(object sender, EventArgs e) {
            var isEmptyCoefs = slaeNullableMatrixes.Coefs.FindFirstNullPosition();
            var isEmptyConsts = slaeNullableMatrixes.Consts.FindFirstNullPosition();
            if (isEmptyCoefs == null && isEmptyConsts == null) {
                SlaeData.InputData data = new SlaeData.InputData(
                    StringUtils.MethodNameToEnumMap[comboBoxMethod.Text],
                    slaeNullableMatrixes.Coefs.ToMatrix(),
                    slaeNullableMatrixes.Consts.ToMatrix(),
                    (int)numericUpDownAccuracy.Value,
                    (int)numericUpDownIterMeth.Value,
                    (int)numericUpDownIterRem.Value
                );
                var form = new SolutionForm(data);
                form.Show();
            } else {
                int i = isEmptyCoefs != null ? isEmptyCoefs.Value.Row : isEmptyConsts.Value.Row;
                int j = isEmptyCoefs != null ? isEmptyCoefs.Value.Row : slaeNullableMatrixes.Size;
                MessageBox.Show(
                    $"There is an empty cell:\nRow: {i+1}, Column: {j+1}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}