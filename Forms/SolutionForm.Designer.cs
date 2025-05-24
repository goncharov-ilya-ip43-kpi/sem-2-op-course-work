using System.Windows.Forms;

namespace SLAE.Forms {
    partial class SolutionForm {
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code
        private void InitializeComponent() {
            components = new System.ComponentModel.Container();
            labelSystem = new Label();
            labelMethodNameName = new Label();
            labelAccuracyName = new Label();
            labelMaxIterRemName = new Label();
            labelMaxIterMethName = new Label();
            labelMethodNameValue = new Label();
            labelAccuracyValue = new Label();
            labelMaxIterRemValue = new Label();
            labelMaxIterMethValue = new Label();
            labelTimeValue = new Label();
            labelIterName = new Label();
            labelIterValue = new Label();
            labelTimeName = new Label();
            labelCompValue = new Label();
            labelCompName = new Label();
            buttonFileSaving = new Button();
            labelSolving = new Label();
            labelIterNumberName = new Label();
            numericUpDownIterNumberValue = new NumericUpDown();
            dataGridViewSystem = new DataGridView();
            dataGridViewSolving = new DataGridView();
            dataGridViewIter = new DataGridView();
            toolTipIterNumberRange = new ToolTip(components);
            plotViewSchedule = new OxyPlot.WindowsForms.PlotView();
            ((System.ComponentModel.ISupportInitialize)numericUpDownIterNumberValue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSystem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSolving).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIter).BeginInit();
            SuspendLayout();
            // 
            // labelSystem
            // 
            labelSystem.AutoSize = true;
            labelSystem.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelSystem.Location = new Point(366, 23);
            labelSystem.Name = "labelSystem";
            labelSystem.Size = new Size(63, 19);
            labelSystem.TabIndex = 0;
            labelSystem.Text = "SYSTEM";
            // 
            // labelMethodNameName
            // 
            labelMethodNameName.AutoSize = true;
            labelMethodNameName.Location = new Point(147, 257);
            labelMethodNameName.Name = "labelMethodNameName";
            labelMethodNameName.Size = new Size(103, 19);
            labelMethodNameName.TabIndex = 1;
            labelMethodNameName.Text = "Method name:";
            // 
            // labelAccuracyName
            // 
            labelAccuracyName.AutoSize = true;
            labelAccuracyName.Location = new Point(179, 285);
            labelAccuracyName.Name = "labelAccuracyName";
            labelAccuracyName.Size = new Size(71, 19);
            labelAccuracyName.TabIndex = 2;
            labelAccuracyName.Text = "Accuracy:";
            // 
            // labelMaxIterRemName
            // 
            labelMaxIterRemName.AutoSize = true;
            labelMaxIterRemName.Location = new Point(56, 314);
            labelMaxIterRemName.Name = "labelMaxIterRemName";
            labelMaxIterRemName.Size = new Size(194, 19);
            labelMaxIterRemName.TabIndex = 5;
            labelMaxIterRemName.Text = "Max iterations to remember:";
            // 
            // labelMaxIterMethName
            // 
            labelMaxIterMethName.AutoSize = true;
            labelMaxIterMethName.Location = new Point(74, 342);
            labelMaxIterMethName.Name = "labelMaxIterMethName";
            labelMaxIterMethName.Size = new Size(176, 19);
            labelMaxIterMethName.TabIndex = 6;
            labelMaxIterMethName.Text = "Max iterations in method:";
            // 
            // labelMethodNameValue
            // 
            labelMethodNameValue.AutoSize = true;
            labelMethodNameValue.Location = new Point(271, 257);
            labelMethodNameValue.Name = "labelMethodNameValue";
            labelMethodNameValue.Size = new Size(43, 19);
            labelMethodNameValue.TabIndex = 7;
            labelMethodNameValue.Text = "None";
            // 
            // labelAccuracyValue
            // 
            labelAccuracyValue.AutoSize = true;
            labelAccuracyValue.Location = new Point(271, 285);
            labelAccuracyValue.Name = "labelAccuracyValue";
            labelAccuracyValue.Size = new Size(43, 19);
            labelAccuracyValue.TabIndex = 8;
            labelAccuracyValue.Text = "None";
            // 
            // labelMaxIterRemValue
            // 
            labelMaxIterRemValue.AutoSize = true;
            labelMaxIterRemValue.Location = new Point(271, 314);
            labelMaxIterRemValue.Name = "labelMaxIterRemValue";
            labelMaxIterRemValue.Size = new Size(43, 19);
            labelMaxIterRemValue.TabIndex = 9;
            labelMaxIterRemValue.Text = "None";
            // 
            // labelMaxIterMethValue
            // 
            labelMaxIterMethValue.AutoSize = true;
            labelMaxIterMethValue.Location = new Point(271, 342);
            labelMaxIterMethValue.Name = "labelMaxIterMethValue";
            labelMaxIterMethValue.Size = new Size(43, 19);
            labelMaxIterMethValue.TabIndex = 10;
            labelMaxIterMethValue.Text = "None";
            // 
            // labelTimeValue
            // 
            labelTimeValue.AutoSize = true;
            labelTimeValue.Location = new Point(670, 257);
            labelTimeValue.Name = "labelTimeValue";
            labelTimeValue.Size = new Size(43, 19);
            labelTimeValue.TabIndex = 12;
            labelTimeValue.Text = "None";
            // 
            // labelIterName
            // 
            labelIterName.AutoSize = true;
            labelIterName.Location = new Point(494, 285);
            labelIterName.Name = "labelIterName";
            labelIterName.Size = new Size(152, 19);
            labelIterName.TabIndex = 11;
            labelIterName.Text = "Quantity of iterations:";
            // 
            // labelIterValue
            // 
            labelIterValue.AutoSize = true;
            labelIterValue.Location = new Point(670, 285);
            labelIterValue.Name = "labelIterValue";
            labelIterValue.Size = new Size(43, 19);
            labelIterValue.TabIndex = 14;
            labelIterValue.Text = "None";
            // 
            // labelTimeName
            // 
            labelTimeName.AutoSize = true;
            labelTimeName.Location = new Point(568, 257);
            labelTimeName.Name = "labelTimeName";
            labelTimeName.Size = new Size(78, 19);
            labelTimeName.TabIndex = 13;
            labelTimeName.Text = "Total time:";
            // 
            // labelCompValue
            // 
            labelCompValue.AutoSize = true;
            labelCompValue.Location = new Point(670, 314);
            labelCompValue.Name = "labelCompValue";
            labelCompValue.Size = new Size(43, 19);
            labelCompValue.TabIndex = 16;
            labelCompValue.Text = "None";
            // 
            // labelCompName
            // 
            labelCompName.AutoSize = true;
            labelCompName.Location = new Point(474, 314);
            labelCompName.Name = "labelCompName";
            labelCompName.Size = new Size(172, 19);
            labelCompName.TabIndex = 15;
            labelCompName.Text = "Quantity of comparisons:";
            // 
            // buttonFileSaving
            // 
            buttonFileSaving.BackColor = Color.FromArgb(166, 143, 75);
            buttonFileSaving.FlatStyle = FlatStyle.Flat;
            buttonFileSaving.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            buttonFileSaving.Location = new Point(12, 759);
            buttonFileSaving.Name = "buttonFileSaving";
            buttonFileSaving.Size = new Size(776, 27);
            buttonFileSaving.TabIndex = 19;
            buttonFileSaving.Text = "SAVE AS FILE";
            buttonFileSaving.UseVisualStyleBackColor = true;
            buttonFileSaving.Click += buttonFileSaving_Click;
            // 
            // labelSolving
            // 
            labelSolving.AutoSize = true;
            labelSolving.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelSolving.Location = new Point(163, 385);
            labelSolving.Name = "labelSolving";
            labelSolving.Size = new Size(68, 19);
            labelSolving.TabIndex = 20;
            labelSolving.Text = "SOLVING";
            // 
            // labelIterNumberName
            // 
            labelIterNumberName.AutoSize = true;
            labelIterNumberName.Font = new Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelIterNumberName.Location = new Point(463, 385);
            labelIterNumberName.Name = "labelIterNumberName";
            labelIterNumberName.Size = new Size(150, 19);
            labelIterNumberName.TabIndex = 21;
            labelIterNumberName.Text = "ITERATIOIN NUMBER";
            // 
            // numericUpDownIterNumberValue
            // 
            numericUpDownIterNumberValue.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            numericUpDownIterNumberValue.Location = new Point(621, 381);
            numericUpDownIterNumberValue.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownIterNumberValue.Name = "numericUpDownIterNumberValue";
            numericUpDownIterNumberValue.Size = new Size(120, 27);
            numericUpDownIterNumberValue.TabIndex = 22;
            numericUpDownIterNumberValue.TextAlign = HorizontalAlignment.Right;
            toolTipIterNumberRange.SetToolTip(numericUpDownIterNumberValue, "Loading...");
            numericUpDownIterNumberValue.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownIterNumberValue.ValueChanged += numericUpDownIterNumberValue_ValueChanged;
            // 
            // dataGridViewSystem
            // 
            dataGridViewSystem.AllowUserToAddRows = false;
            dataGridViewSystem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSystem.Location = new Point(12, 45);
            dataGridViewSystem.Name = "dataGridViewSystem";
            dataGridViewSystem.ReadOnly = true;
            dataGridViewSystem.RowHeadersWidth = 60;
            dataGridViewSystem.Size = new Size(776, 183);
            dataGridViewSystem.TabIndex = 23;
            // 
            // dataGridViewSolving
            // 
            dataGridViewSolving.AllowUserToAddRows = false;
            dataGridViewSolving.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSolving.Location = new Point(12, 413);
            dataGridViewSolving.Name = "dataGridViewSolving";
            dataGridViewSolving.ReadOnly = true;
            dataGridViewSolving.RowHeadersWidth = 60;
            dataGridViewSolving.Size = new Size(376, 330);
            dataGridViewSolving.TabIndex = 24;
            // 
            // dataGridViewIter
            // 
            dataGridViewIter.AllowUserToAddRows = false;
            dataGridViewIter.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIter.Location = new Point(412, 413);
            dataGridViewIter.Name = "dataGridViewIter";
            dataGridViewIter.ReadOnly = true;
            dataGridViewIter.RowHeadersWidth = 60;
            dataGridViewIter.Size = new Size(376, 330);
            dataGridViewIter.TabIndex = 25;
            // 
            // plotViewSchedule
            // 
            plotViewSchedule.Location = new Point(12, 792);
            plotViewSchedule.Name = "plotViewSchedule";
            plotViewSchedule.PanCursor = Cursors.Hand;
            plotViewSchedule.Size = new Size(776, 776);
            plotViewSchedule.TabIndex = 28;
            plotViewSchedule.Text = "plotView1";
            plotViewSchedule.Visible = false;
            plotViewSchedule.ZoomHorizontalCursor = Cursors.SizeWE;
            plotViewSchedule.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotViewSchedule.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // SolutionForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(800, 803);
            Controls.Add(plotViewSchedule);
            Controls.Add(dataGridViewIter);
            Controls.Add(dataGridViewSolving);
            Controls.Add(dataGridViewSystem);
            Controls.Add(numericUpDownIterNumberValue);
            Controls.Add(labelIterNumberName);
            Controls.Add(labelSolving);
            Controls.Add(buttonFileSaving);
            Controls.Add(labelCompValue);
            Controls.Add(labelCompName);
            Controls.Add(labelIterValue);
            Controls.Add(labelTimeName);
            Controls.Add(labelTimeValue);
            Controls.Add(labelIterName);
            Controls.Add(labelMaxIterMethValue);
            Controls.Add(labelMaxIterRemValue);
            Controls.Add(labelAccuracyValue);
            Controls.Add(labelMethodNameValue);
            Controls.Add(labelMaxIterMethName);
            Controls.Add(labelMaxIterRemName);
            Controls.Add(labelAccuracyName);
            Controls.Add(labelMethodNameName);
            Controls.Add(labelSystem);
            Font = new Font("Calibri", 12F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "SolutionForm";
            Text = "Solution";
            Load += SolutionForm_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDownIterNumberValue).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSystem).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSolving).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIter).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelSystem;
        private Label labelMethodNameName;
        private Label labelAccuracyName;
        private Label labelMaxIterRemName;
        private Label labelMaxIterMethName;
        private Label labelMethodNameValue;
        private Label labelAccuracyValue;
        private Label labelMaxIterRemValue;
        private Label labelMaxIterMethValue;
        private Label labelTimeValue;
        private Label labelIterName;
        private Label labelIterValue;
        private Label labelTimeName;
        private Label labelCompValue;
        private Label labelCompName;
        private Button buttonFileSaving;
        private Label labelSolving;
        private Label labelIterNumberName;
        private NumericUpDown numericUpDownIterNumberValue;
        private DataGridView dataGridViewSystem;
        private DataGridView dataGridViewSolving;
        private DataGridView dataGridViewIter;
        private ToolTip toolTipIterNumberRange;
        private OxyPlot.WindowsForms.PlotView plotViewSchedule;
    }
}