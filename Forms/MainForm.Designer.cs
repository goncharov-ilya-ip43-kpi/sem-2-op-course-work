namespace SLAE.Forms {
    partial class MainForm {
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code
        private void InitializeComponent() {
            Color BUTTON_COLLOR = Color.FromArgb(166, 143, 75);
            const decimal numericUpDownSizeMinimum = 2;
            const decimal numericUpDownSizeMaximum = 500;
            const decimal numericUpDownSizeValue = 2;
            const decimal numericUpDownAccuracyMinimum = 1;
            const decimal numericUpDownAccuracyMaximum = 15;
            const decimal numericUpDownAccuracyValue = 8;
            const decimal numericUpDownIterRemMinimum = 0;
            const decimal numericUpDownIterRemMaximum = 1000000;
            const decimal numericUpDownIterRemIncrement = 1000;
            const decimal numericUpDownIterRemValue = 20000;
            const decimal numericUpDownIterMethMinimum = 5000;
            const decimal numericUpDownIterMethMaximum = 1000000;
            const decimal numericUpDownIterMethIncrement = 1000;
            const decimal numericUpDownIterMethValue = 200000;

            components = new System.ComponentModel.Container();
            buttonOk = new Button();
            buttonCalc = new Button();
            labelSize = new Label();
            labelMethodName = new Label();
            labelAccuracy = new Label();
            labelIterRem = new Label();
            labelIterMeth = new Label();
            comboBoxMethod = new ComboBox();
            dataGridViewEqns = new DataGridView();
            numericUpDownSize = new NumericUpDown();
            numericUpDownAccuracy = new NumericUpDown();
            numericUpDownIterRem = new NumericUpDown();
            numericUpDownIterMeth = new NumericUpDown();
            toolTipAccuracy = new ToolTip(components);
            toolTipIterRem = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dataGridViewEqns).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAccuracy).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownIterRem).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownIterMeth).BeginInit();
            SuspendLayout();
            // 
            // buttonOk
            // 
            buttonOk.BackColor = BUTTON_COLLOR;
            buttonOk.FlatStyle = FlatStyle.Flat;
            buttonOk.Font = new Font("Calibri", 10F, FontStyle.Bold);
            buttonOk.Location = new Point(449, 20);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(75, 27);
            buttonOk.TabIndex = 2;
            buttonOk.Text = "OK";
            buttonOk.UseVisualStyleBackColor = false;
            buttonOk.Click += buttonOk_Click;
            // 
            // buttonCalc
            // 
            buttonCalc.BackColor = BUTTON_COLLOR;
            buttonCalc.FlatStyle = FlatStyle.Flat;
            buttonCalc.Font = new Font("Calibri", 12F, FontStyle.Bold);
            buttonCalc.Location = new Point(14, 409);
            buttonCalc.Name = "buttonCalc";
            buttonCalc.Size = new Size(718, 30);
            buttonCalc.TabIndex = 8;
            buttonCalc.Text = "CALCULATE";
            buttonCalc.UseVisualStyleBackColor = false;
            buttonCalc.Click += buttonCalc_Click;
            // 
            // labelSize
            // 
            labelSize.AutoSize = true;
            labelSize.Font = new Font("Microsoft Sans Serif", 12.5F, FontStyle.Bold);
            labelSize.Location = new Point(247, 25);
            labelSize.Name = "labelSize";
            labelSize.Size = new Size(48, 20);
            labelSize.TabIndex = 8;
            labelSize.Text = "SIZE";
            // 
            // labelMethodName
            // 
            labelMethodName.AutoSize = true;
            labelMethodName.Location = new Point(58, 291);
            labelMethodName.Name = "labelMethodName";
            labelMethodName.Size = new Size(103, 19);
            labelMethodName.TabIndex = 9;
            labelMethodName.Text = "Method name:";
            // 
            // labelAccuracy
            // 
            labelAccuracy.AutoSize = true;
            labelAccuracy.Location = new Point(90, 355);
            labelAccuracy.Name = "labelAccuracy";
            labelAccuracy.Size = new Size(71, 19);
            labelAccuracy.TabIndex = 10;
            labelAccuracy.Text = "Accuracy:";
            // 
            // labelIterRem
            // 
            labelIterRem.AutoSize = true;
            labelIterRem.Location = new Point(352, 291);
            labelIterRem.Name = "labelIterRem";
            labelIterRem.Size = new Size(194, 19);
            labelIterRem.TabIndex = 11;
            labelIterRem.Text = "Max iterations to remember:";
            // 
            // labelIterMeth
            // 
            labelIterMeth.AutoSize = true;
            labelIterMeth.Location = new Point(370, 355);
            labelIterMeth.Name = "labelIterMeth";
            labelIterMeth.Size = new Size(176, 19);
            labelIterMeth.TabIndex = 12;
            labelIterMeth.Text = "Max iterations in method:";
            // 
            // comboBoxMethod
            // 
            comboBoxMethod.FormattingEnabled = true;
            comboBoxMethod.Location = new Point(167, 288);
            comboBoxMethod.Name = "comboBoxMethod";
            comboBoxMethod.Size = new Size(121, 27);
            comboBoxMethod.TabIndex = 4;
            comboBoxMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            // 
            // dataGridViewEqns
            // 
            dataGridViewEqns.AllowUserToAddRows = false;
            dataGridViewEqns.AllowUserToDeleteRows = false;
            dataGridViewEqns.AllowUserToResizeColumns = false;
            dataGridViewEqns.AllowUserToResizeRows = false;
            dataGridViewEqns.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewEqns.Location = new Point(14, 61);
            dataGridViewEqns.Name = "dataGridViewEqns";
            dataGridViewEqns.RowHeadersWidth = 60;
            dataGridViewEqns.Size = new Size(718, 205);
            dataGridViewEqns.TabIndex = 3;
            dataGridViewEqns.EditingControlShowing += dataGridViewEqns_EditingControlShowing;
            dataGridViewEqns.CellValidating += dataGridViewEqns_CellValidating;
            // 
            // numericUpDownSize
            // 
            numericUpDownSize.Location = new Point(307, 21);
            numericUpDownSize.Maximum = numericUpDownSizeMaximum;
            numericUpDownSize.Minimum = numericUpDownSizeMinimum;
            numericUpDownSize.Name = "numericUpDownSize";
            numericUpDownSize.Size = new Size(120, 27);
            numericUpDownSize.TabIndex = 1;
            numericUpDownSize.TextAlign = HorizontalAlignment.Right;
            numericUpDownSize.Value = numericUpDownSizeValue;
            // 
            // numericUpDownAccuracy
            // 
            numericUpDownAccuracy.Location = new Point(167, 353);
            numericUpDownAccuracy.Maximum = numericUpDownAccuracyMaximum;
            numericUpDownAccuracy.Minimum = numericUpDownAccuracyMinimum;
            numericUpDownAccuracy.Name = "numericUpDownAccuracy";
            numericUpDownAccuracy.Size = new Size(120, 27);
            numericUpDownAccuracy.TabIndex = 5;
            numericUpDownAccuracy.TextAlign = HorizontalAlignment.Right;
            toolTipAccuracy.SetToolTip(numericUpDownAccuracy, "Digits after point (example 2 = 0.01)");
            numericUpDownAccuracy.Value = numericUpDownAccuracyValue;
            // 
            // numericUpDownIterRem
            // 
            numericUpDownIterRem.Increment = numericUpDownIterRemIncrement;
            numericUpDownIterRem.Location = new Point(552, 288);
            numericUpDownIterRem.Maximum = numericUpDownIterRemMaximum;
            numericUpDownIterRem.Minimum = numericUpDownIterRemMinimum;
            numericUpDownIterRem.Name = "numericUpDownIterRem";
            numericUpDownIterRem.Size = new Size(120, 27);
            numericUpDownIterRem.TabIndex = 6;
            numericUpDownIterRem.TextAlign = HorizontalAlignment.Right;
            toolTipIterRem.SetToolTip(numericUpDownIterRem, "Warning: Larger values ​​may require more time and RAM");
            numericUpDownIterRem.Value = numericUpDownIterRemValue;
            // 
            // numericUpDownIterMeth
            // 
            numericUpDownIterMeth.Increment = numericUpDownIterMethIncrement;
            numericUpDownIterMeth.Location = new Point(552, 353);
            numericUpDownIterMeth.Maximum = numericUpDownIterMethMaximum;
            numericUpDownIterMeth.Minimum = numericUpDownIterMethMinimum;
            numericUpDownIterMeth.Name = "numericUpDownIterMeth";
            numericUpDownIterMeth.Size = new Size(120, 27);
            numericUpDownIterMeth.TabIndex = 7;
            numericUpDownIterMeth.TextAlign = HorizontalAlignment.Right;
            numericUpDownIterMeth.Value = numericUpDownIterMethValue;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Lavender;
            ClientSize = new Size(750, 455);
            Controls.Add(buttonOk);
            Controls.Add(buttonCalc);
            Controls.Add(numericUpDownSize);
            Controls.Add(numericUpDownAccuracy);
            Controls.Add(numericUpDownIterRem);
            Controls.Add(numericUpDownIterMeth);
            Controls.Add(dataGridViewEqns);
            Controls.Add(comboBoxMethod);
            Controls.Add(labelSize);
            Controls.Add(labelMethodName);
            Controls.Add(labelAccuracy);
            Controls.Add(labelIterRem);
            Controls.Add(labelIterMeth);
            Font = new Font("Calibri", 12F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Load += MainForm_Load;
            MaximizeBox = false;
            Name = "MainForm";
            Text = "SLAE SOLVER";
            ((System.ComponentModel.ISupportInitialize)dataGridViewEqns).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownAccuracy).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownIterRem).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownIterMeth).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Button buttonOk;
        private Button buttonCalc;
        private Label labelSize;
        private Label labelMethodName;
        private Label labelAccuracy;
        private Label labelIterRem;
        private Label labelIterMeth;
        private ComboBox comboBoxMethod;
        private DataGridView dataGridViewEqns;
        private NumericUpDown numericUpDownSize;
        private NumericUpDown numericUpDownAccuracy;
        private NumericUpDown numericUpDownIterRem;
        private NumericUpDown numericUpDownIterMeth;
        private ToolTip toolTipAccuracy;
        private ToolTip toolTipIterRem;
    }
}